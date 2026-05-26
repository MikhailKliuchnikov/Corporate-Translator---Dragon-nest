using Microsoft.Extensions.Options;
using OpenAI;
using OpenAI.Audio;
using OpenAI.Chat;
using CorporateTranslator.Api.Models.Requests;
using CorporateTranslator.Api.Options;
using CorporateTranslator.Api.Models.Responses;
using System.Text.Json;

namespace CorporateTranslator.Api.Services.OpenAI;

public class OpenAiService : IOpenAiService
{
    private readonly OpenAIClient _client;
    private readonly string _model;
    private readonly string _audioModel;
    private readonly TimeSpan _requestTimeout;
    private readonly TimeSpan _audioRequestTimeout;
    private readonly JsonSerializerOptions _jsonOptions = new()
    {
        PropertyNameCaseInsensitive = true
    };

    public OpenAiService(IOptions<OpenAiOptions> options)
    {
        if (string.IsNullOrWhiteSpace(options.Value.ApiKey))
        {
            throw new InvalidOperationException("OpenAI API key is missing.");
        }

        _client = new OpenAIClient(options.Value.ApiKey);
        _model = ResolveModelName(options.Value.Model, OpenAiOptions.DefaultModel);
        _audioModel = ResolveModelName(options.Value.AudioModel, OpenAiOptions.DefaultAudioModel);
        _requestTimeout = ResolveTimeout(
            options.Value.RequestTimeoutSeconds,
            OpenAiOptions.DefaultRequestTimeoutSeconds);
        _audioRequestTimeout = ResolveTimeout(
            options.Value.AudioRequestTimeoutSeconds,
            OpenAiOptions.DefaultAudioRequestTimeoutSeconds);
    }

    public async Task<TranslationResponse> CreateTranslationResponseAsync(
        string systemPrompt,
        string userPrompt,
        CancellationToken cancellationToken = default)
    {
        using var timeout = CreateTimeoutTokenSource(cancellationToken, _requestTimeout);
        var chatClient = _client.GetChatClient(_model);

        ChatCompletion completion = await chatClient.CompleteChatAsync(
            [
                new SystemChatMessage(systemPrompt),
                new UserChatMessage(userPrompt)
            ],
            new ChatCompletionOptions
            {
                ResponseFormat = ChatResponseFormat.CreateJsonObjectFormat()
            },
            timeout.Token);

        var jsonResponse = completion.Content[0].Text;

        var result = JsonSerializer.Deserialize<TranslationResponse>(
            NormalizeJsonResponse(jsonResponse),
            _jsonOptions);

        return result ?? throw new InvalidOperationException("OpenAI returned an invalid translation response.");
    }

    public async Task<ChatResponse> CreateChatResponseAsync(
        IEnumerable<ChatMessageDTO> messages,
        CancellationToken cancellationToken = default)
    {
        using var timeout = CreateTimeoutTokenSource(cancellationToken, _requestTimeout);
        var chatMessages = new List<ChatMessage>
        {
            new SystemChatMessage("You are a concise assistant inside a Corporate Translator app.")
        };

        foreach (var message in messages)
        {
            if (string.IsNullOrWhiteSpace(message.Content))
            {
                continue;
            }

            switch (message.Role.Trim().ToLowerInvariant())
            {   
                case "user":
                    chatMessages.Add(new UserChatMessage(message.Content));
                    break;

                case "assistant":
                    chatMessages.Add(new AssistantChatMessage(message.Content));
                    break;

                default:
                    throw new ArgumentException($"Unsupported chat role: {message.Role}", nameof(messages));
            }
        }

        if (chatMessages.Count == 1)
        {
            throw new ArgumentException("At least one chat message is required.", nameof(messages));
        }

        var chatClient = _client.GetChatClient(_model);
        ChatCompletion completion = await chatClient.CompleteChatAsync(
            chatMessages,
            null,
            timeout.Token);

        return new ChatResponse
        {
            Reply = GetTextContent(completion)
        };
    }

    public async Task<TranscriptionResponse> TranscribeAudioAsync(
        IFormFile audioFile,
        CancellationToken cancellationToken = default)
    {
        using var timeout = CreateTimeoutTokenSource(cancellationToken, _audioRequestTimeout);

        if (audioFile.Length == 0)
        {
            throw new ArgumentException("Audio file is empty.", nameof(audioFile));
        }

        var audioClient = _client.GetAudioClient(_audioModel);
        await using var audioStream = audioFile.OpenReadStream();

        AudioTranscription transcription = await audioClient.TranscribeAudioAsync(
            audioStream,
            audioFile.FileName,
            null,
            timeout.Token);

        TranscriptionResponse result = new TranscriptionResponse();
        result.Transcript = transcription.Text;

        return result;
    }

    // Helper functions
    private static string GetTextContent(ChatCompletion completion)
    {
        var text = string.Join(
            string.Empty,
            completion.Content.Select(contentPart => contentPart.Text));

        if (string.IsNullOrWhiteSpace(text))
        {
            throw new InvalidOperationException("OpenAI returned an empty response.");
        }

        return text;
    }

    private static string NormalizeJsonResponse(string response)
    {
        var trimmed = response.Trim();

        if (!trimmed.StartsWith("```", StringComparison.Ordinal))
        {
            return trimmed;
        }

        var firstNewLine = trimmed.IndexOf('\n');
        var lastFence = trimmed.LastIndexOf("```", StringComparison.Ordinal);

        if (firstNewLine < 0 || lastFence <= firstNewLine)
        {
            return trimmed;
        }

        return trimmed[(firstNewLine + 1)..lastFence].Trim();
    }

    private static string ResolveModelName(string configuredModel, string defaultModel)
    {
        return string.IsNullOrWhiteSpace(configuredModel)
            ? defaultModel
            : configuredModel.Trim();
    }

    private static TimeSpan ResolveTimeout(int configuredSeconds, int defaultSeconds)
    {
        return TimeSpan.FromSeconds(configuredSeconds > 0
            ? configuredSeconds
            : defaultSeconds);
    }

    private static CancellationTokenSource CreateTimeoutTokenSource(
        CancellationToken requestToken,
        TimeSpan timeout)
    {
        var timeoutSource = CancellationTokenSource.CreateLinkedTokenSource(requestToken);
        timeoutSource.CancelAfter(timeout);
        return timeoutSource;
    }
}
