namespace JobApplication.Application.Features.Auth.Commands.ResetPassword;

using JobApplication.Application.Interfaces;
using JobApplication.Domain.Common;
using JobApplication.Domain.Enums;
using MediatR;
using System.Threading;
using System.Threading.Tasks;

internal class ResetPasswordCommandHandler(
    IIdentityService identityService,
    IOtpService otpService) : IRequestHandler<ResetPasswordCommand, Result>
{
    public async Task<Result> Handle(ResetPasswordCommand request, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(request.Email))
            return Result.Failure(Error.Validation("Auth.ResetPassword.EmailRequired", "Email is required."));
            
        if (string.IsNullOrWhiteSpace(request.Otp))
            return Result.Failure(Error.Validation("Auth.ResetPassword.OtpRequired", "OTP is required."));

        if (string.IsNullOrWhiteSpace(request.NewPassword))
            return Result.Failure(Error.Validation("Auth.ResetPassword.NewPasswordRequired", "New password is required."));

        if (request.NewPassword != request.ConfirmNewPassword)
            return Result.Failure(Error.Validation("Auth.ResetPassword.PasswordMismatch", "New passwords do not match."));

        var userResult = await identityService.GetUserByEmailAsync(request.Email, cancellationToken);
        if (userResult.IsFailure)
            return Result.Failure(Error.Validation("Auth.ResetPassword.InvalidOtp", "OTP is invalid or expired."));

        var user = userResult.Value;
        var isValidOtp = await otpService.VerifyAsync(OtpPurpose.PasswordReset, user.Email!, request.Otp, cancellationToken);
        if (!isValidOtp)
            return Result.Failure(Error.Validation("Auth.ResetPassword.InvalidOtp", "OTP is invalid or expired."));

        var tokenResult = await identityService.GeneratePasswordResetTokenAsync(user, cancellationToken);
        if (tokenResult.IsFailure)
            return Result.Failure(tokenResult.Error!);

        var resetResult = await identityService.ResetPasswordAsync(user, tokenResult.Value, request.NewPassword, cancellationToken);
        if (resetResult.IsFailure)
            return Result.Failure(resetResult.Error!);

        await identityService.RevokeAllRefreshTokensAsync(user, cancellationToken);

        return Result.Success();
    }
}
