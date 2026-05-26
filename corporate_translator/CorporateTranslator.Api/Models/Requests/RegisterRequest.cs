using CorporateTranslator.Api.Validation;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace CorporateTranslator.Api.Models.Requests;

public class RegisterRequest
{
    [Required(ErrorMessage = "email is required.")]
    [EmailAddress(ErrorMessage = "email must be a valid email address.")]
    [JsonPropertyName("email")]
    public string Email { get; set; } = string.Empty;

    [Required(ErrorMessage = "password is required.")]
    [JsonPropertyName("password")]
    public string Password { get; set; } = string.Empty;

    [Required(ErrorMessage = "display_name is required.")]
    [NotWhiteSpace(ErrorMessage = "display_name must not be empty.")]
    [MaxLength(100, ErrorMessage = "display_name must be 100 characters or fewer.")]
    [JsonPropertyName("display_name")]
    public string DisplayName { get; set; } = string.Empty;

    [JsonPropertyName("invite_code")]
    public string? InviteCode { get; set; }
}
