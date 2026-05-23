using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace CorporateTranslator.Api.Models.Requests;

public class LoginRequest
{
    [Required(ErrorMessage = "email is required.")]
    [EmailAddress(ErrorMessage = "email must be a valid email address.")]
    [JsonPropertyName("email")]
    public string Email { get; set; } = string.Empty;

    [Required(ErrorMessage = "password is required.")]
    [JsonPropertyName("password")]
    public string Password { get; set; } = string.Empty;
}
