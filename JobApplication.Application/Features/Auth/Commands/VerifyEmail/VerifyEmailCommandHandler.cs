namespace JobApplication.Application.Features.Auth.Commands.VerifyEmail;

using JobApplication.Application.Interfaces;
using JobApplication.Domain.Common;
using JobApplication.Domain.Enums;
using MediatR;
using System.Threading;
using System.Threading.Tasks;

internal class VerifyEmailCommandHandler(
    IIdentityService identityService,
    IOtpService otpService) : IRequestHandler<VerifyEmailCommand, Result>
{
    public async Task<Result> Handle(VerifyEmailCommand request, CancellationToken cancellationToken)
    {
        if (request is null)
            return Result.Failure(Error.Validation("Auth.VerifyEmail.Empty", "Request cannot be null."));

        if (string.IsNullOrWhiteSpace(request.Email) || !request.Email.Contains('@'))
            return Result.Failure(Error.Validation("Auth.VerifyEmail.EmailInvalid", "A valid email is required."));

        if (string.IsNullOrWhiteSpace(request.Otp))
            return Result.Failure(Error.Validation("Auth.VerifyEmail.OtpRequired", "OTP is required."));

        var userResult = await identityService.GetUserByEmailAsync(request.Email, cancellationToken);
        if (userResult.IsFailure)
            return Result.Failure(Error.Validation("Auth.VerifyEmail.InvalidOrExpiredOtp", "OTP is invalid or expired."));

        var user = userResult.Value;
        if (await identityService.IsEmailConfirmedAsync(user, cancellationToken))
            return Result.Success();

        var isValidOtp = await otpService.VerifyAsync(OtpPurpose.EmailVerification, user.Email!, request.Otp, cancellationToken);
        if (!isValidOtp)
            return Result.Failure(Error.Validation("Auth.VerifyEmail.InvalidOrExpiredOtp", "OTP is invalid or expired."));

        return await identityService.MarkEmailConfirmedAsync(user, cancellationToken);
    }
}
