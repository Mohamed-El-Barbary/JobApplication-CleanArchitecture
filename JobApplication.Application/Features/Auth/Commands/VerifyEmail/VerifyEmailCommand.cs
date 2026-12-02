namespace JobApplication.Application.Features.Auth.Commands.VerifyEmail;

using JobApplication.Domain.Common;
using MediatR;
public record VerifyEmailCommand(string Email, string Otp) : IRequest<Result>;
