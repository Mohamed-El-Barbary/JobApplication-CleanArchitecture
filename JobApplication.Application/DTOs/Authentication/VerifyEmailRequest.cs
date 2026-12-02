namespace JobApplication.Application.DTOs.Authentication;

public class VerifyEmailRequest
{
    public string Email { get; set; } = default!;
    public string Otp { get; set; } = default!;
}
