#!/usr/bin/env bash
set -euo pipefail

BASE_URL="${BASE_URL:-https://corporate-translator-api-78jch.ondigitalocean.app}"
RUN_AI_CHECKS="${RUN_AI_CHECKS:-false}"
RUN_VOICE_CHECK="${RUN_VOICE_CHECK:-false}"

TEST_EMAIL="${TEST_EMAIL:-}"
TEST_PASSWORD="${TEST_PASSWORD:-}"
INVITE_CODE="${INVITE_CODE:-}"
ADMIN_EMAIL="${ADMIN_EMAIL:-}"
ADMIN_PASSWORD="${ADMIN_PASSWORD:-}"
VOICE_FILE="${VOICE_FILE:-}"

TOKEN=""
ADMIN_TOKEN=""

require_command() {
  if ! command -v "$1" >/dev/null 2>&1; then
    echo "Missing required command: $1" >&2
    exit 1
  fi
}

require_env() {
  if [ -z "${!1:-}" ]; then
    echo "Missing required environment variable: $1" >&2
    exit 1
  fi
}

print_step() {
  printf "\n==> %s\n" "$1"
}

request() {
  local method="$1"
  local path="$2"
  local expected_status="$3"
  shift 3

  local response
  local body
  local status

  response="$(curl -sS -w $'\n%{http_code}' -X "$method" "$BASE_URL$path" "$@")"
  body="$(printf '%s' "$response" | sed '$d')"
  status="$(printf '%s' "$response" | tail -n 1)"

  if [ "$status" != "$expected_status" ]; then
    echo "Expected $method $path to return $expected_status, got $status" >&2
    echo "$body" >&2
    exit 1
  fi

  printf '%s' "$body"
}

json_request() {
  local method="$1"
  local path="$2"
  local expected_status="$3"
  local json="$4"

  request "$method" "$path" "$expected_status" \
    -H "Content-Type: application/json" \
    --data "$json"
}

auth_json_request() {
  local method="$1"
  local path="$2"
  local expected_status="$3"
  local token="$4"
  local json="$5"

  request "$method" "$path" "$expected_status" \
    -H "Authorization: Bearer $token" \
    -H "Content-Type: application/json" \
    --data "$json"
}

extract_access_token() {
  jq -r '.accessToken // .access_token // empty'
}

require_command curl
require_command jq

print_step "Public health"
request GET "/health" 200 | jq .

print_step "Public capabilities"
capabilities="$(request GET "/capabilities" 200)"
printf '%s' "$capabilities" | jq .

for prompt in simplify formal clarify translate_sv translate_en dark_humour custom_prompt; do
  if ! printf '%s' "$capabilities" | jq -e --arg prompt "$prompt" '.prompts[] | select(.key == $prompt)' >/dev/null; then
    echo "Missing prompt in /capabilities: $prompt" >&2
    exit 1
  fi
done

print_step "Protected endpoint rejects missing token"
request POST "/translate" 401 \
  -H "Content-Type: application/json" \
  --data '{"text_input":"Hello","prompt":"simplify","custom_prompt":"","client":"website"}' >/dev/null
echo "OK"

require_env TEST_EMAIL
require_env TEST_PASSWORD
require_env INVITE_CODE

print_step "Register test user"
register_payload="$(jq -n \
  --arg email "$TEST_EMAIL" \
  --arg password "$TEST_PASSWORD" \
  --arg display_name "Deploy Verification User" \
  --arg invite_code "$INVITE_CODE" \
  '{email:$email,password:$password,display_name:$display_name,invite_code:$invite_code}')"

register_response="$(curl -sS -w $'\n%{http_code}' -X POST "$BASE_URL/auth/register" \
  -H "Content-Type: application/json" \
  --data "$register_payload")"
register_body="$(printf '%s' "$register_response" | sed '$d')"
register_status="$(printf '%s' "$register_response" | tail -n 1)"

if [ "$register_status" = "201" ]; then
  printf '%s' "$register_body" | jq .
elif [ "$register_status" = "400" ]; then
  echo "Registration returned 400. Continuing because the test user may already exist."
else
  echo "Expected POST /auth/register to return 201 or 400, got $register_status" >&2
  echo "$register_body" >&2
  exit 1
fi

print_step "Login test user"
login_payload="$(jq -n \
  --arg email "$TEST_EMAIL" \
  --arg password "$TEST_PASSWORD" \
  '{email:$email,password:$password}')"
login_body="$(json_request POST "/auth/login" 200 "$login_payload")"
TOKEN="$(printf '%s' "$login_body" | extract_access_token)"

if [ -z "$TOKEN" ]; then
  echo "Login response did not contain accessToken/access_token." >&2
  echo "$login_body" | jq . >&2
  exit 1
fi
echo "OK"

print_step "Current user"
request GET "/auth/me" 200 -H "Authorization: Bearer $TOKEN" | jq .

if [ "$RUN_AI_CHECKS" != "true" ]; then
  print_step "Skipping AI checks"
  echo "Set RUN_AI_CHECKS=true to test translate/chat. Set RUN_VOICE_CHECK=true and VOICE_FILE=/path/file to test voice."
else
  print_step "Translate prompts"
  for prompt in simplify formal clarify translate_sv translate_en dark_humour; do
    payload="$(jq -n \
      --arg text_input "We need to align on next steps." \
      --arg prompt "$prompt" \
      '{text_input:$text_input,prompt:$prompt,custom_prompt:"",client:"website"}')"
    auth_json_request POST "/translate" 200 "$TOKEN" "$payload" | jq -e '.output | length > 0' >/dev/null
    echo "$prompt OK"
  done

  print_step "Translate custom prompt"
  custom_payload="$(jq -n \
    --arg text_input "We need to align on next steps." \
    '{text_input:$text_input,prompt:"custom_prompt",custom_prompt:"Make this warmer and clearer.",client:"website"}')"
  auth_json_request POST "/translate" 200 "$TOKEN" "$custom_payload" | jq -e '.output | length > 0' >/dev/null
  echo "custom_prompt OK"

  print_step "Chat"
  chat_payload="$(jq -n '{messages:[{role:"user",content:"Make this sentence easier to understand: We need alignment."}]}')"
  auth_json_request POST "/chat" 200 "$TOKEN" "$chat_payload" | jq .
fi

if [ "$RUN_VOICE_CHECK" = "true" ]; then
  require_env VOICE_FILE
  if [ ! -f "$VOICE_FILE" ]; then
    echo "VOICE_FILE does not exist: $VOICE_FILE" >&2
    exit 1
  fi

  print_step "Voice"
  request POST "/voice" 200 \
    -H "Authorization: Bearer $TOKEN" \
    -F "audioFile=@$VOICE_FILE" \
    -F "prompt=simplify" \
    -F "custom_prompt=" | jq .
fi

if [ -n "$ADMIN_EMAIL" ] && [ -n "$ADMIN_PASSWORD" ]; then
  print_step "Login admin"
  admin_login_payload="$(jq -n \
    --arg email "$ADMIN_EMAIL" \
    --arg password "$ADMIN_PASSWORD" \
    '{email:$email,password:$password}')"
  admin_login_body="$(json_request POST "/auth/login" 200 "$admin_login_payload")"
  ADMIN_TOKEN="$(printf '%s' "$admin_login_body" | extract_access_token)"

  if [ -z "$ADMIN_TOKEN" ]; then
    echo "Admin login response did not contain accessToken/access_token." >&2
    echo "$admin_login_body" | jq . >&2
    exit 1
  fi

  print_step "Admin usage summary"
  request GET "/admin/usage/summary" 200 -H "Authorization: Bearer $ADMIN_TOKEN" | jq .

  print_step "Admin usage prompts"
  request GET "/admin/usage/prompts" 200 -H "Authorization: Bearer $ADMIN_TOKEN" | jq .

  print_step "Admin usage clients"
  request GET "/admin/usage/clients" 200 -H "Authorization: Bearer $ADMIN_TOKEN" | jq .

  print_step "Admin usage errors"
  request GET "/admin/usage/errors" 200 -H "Authorization: Bearer $ADMIN_TOKEN" | jq .
else
  print_step "Skipping admin checks"
  echo "Set ADMIN_EMAIL and ADMIN_PASSWORD to verify admin telemetry endpoints."
fi

print_step "Verification complete"
