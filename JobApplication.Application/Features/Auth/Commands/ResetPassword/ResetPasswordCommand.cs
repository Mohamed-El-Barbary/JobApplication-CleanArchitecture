namespace JobApplication.Application.Features.Auth.Commands.ResetPassword;

using JobApplication.Domain.Common;
using MediatR;

public record ResetPasswordCommand(string Email, string Otp, string NewPassword, string ConfirmNewPassword) : IRequest<Result>;
