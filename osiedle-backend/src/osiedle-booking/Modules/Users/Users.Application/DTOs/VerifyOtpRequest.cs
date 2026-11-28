using System.ComponentModel.DataAnnotations;

namespace Users.Application.DTOs;

public sealed record VerifyOtpRequest(
    [Required]
    [RegularExpression(@"^[a-zA-Z0-9._%+-]+@[a-zA-Z0-9.-]+\.[a-zA-Z]{2,}$", ErrorMessage = "Invalid email format")]
    string Email,
    [Required]
    [RegularExpression(@"^\d{6}$", ErrorMessage = "Invalid OTP format")]
    string Code
    );