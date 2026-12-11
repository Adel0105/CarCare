using System.ComponentModel.DataAnnotations;

namespace CarCare.Application.Auth;

public class LoginRequestDto : IValidatableObject
{
    [Required]
    [EmailAddress]
    public string Email { get; set; } = string.Empty;

    [Required]
    public string Password { get; set; } = string.Empty;

    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        if (string.IsNullOrWhiteSpace(Email))
        {
            yield return new ValidationResult(
                "Email must not be empty or whitespace.",
                [nameof(Email)]);
        }

        if (string.IsNullOrWhiteSpace(Password))
        {
            yield return new ValidationResult(
                "Password must not be empty or whitespace.",
                [nameof(Password)]);
        }
    }
}
