using Cirvo.Application.Common.Constants;
using Cirvo.Application.Common.Helpers;
using Cirvo.Application.Common.Interfaces;
using Cirvo.Application.Common.Models;
using Cirvo.Domain.Common.Identifiers;
using Cirvo.Domain.Enums;
using Cirvo.Domain.Identity;
using Cirvo.Domain.Identity.Entities;
using Cirvo.Domain.Results;
using Cirvo.Domain.Tenancy.Entities;
using FluentValidation;
using Microsoft.Extensions.Logging;

namespace Cirvo.Application.Features.Members;

internal sealed class AcceptInvitationCommandHandler(
    ITenancyStore tenancyStore,
    IJwtTokenService tokenService,
    IPasswordHasher passwordHasher,
    IClientRequestContext clientContext,
    IRateLimiter rateLimiter,
    TimeProvider clock) : ICommandHandler<AcceptInvitationCommand, AcceptedInvitationDto>
{
    public async Task<Result<AcceptedInvitationDto>> Handle(AcceptInvitationCommand request, CancellationToken cancellationToken)
    {
        var ipKey = string.IsNullOrWhiteSpace(clientContext.IpAddress) ? "unknown" : clientContext.IpAddress.Trim();
        var limit = await rateLimiter.TryAcquireAsync($"auth:invite-accept:ip:{ipKey}", 20, TimeSpan.FromMinutes(15), cancellationToken);
        if (!limit.Allowed)
        {
            return Error.TooManyRequests(ErrorCodes.RateLimit.Exceeded, "Too many requests.", Math.Max(1, (int)Math.Ceiling(limit.RetryAfter.TotalSeconds)));
        }

        var tokenHash = tokenService.HashSecret(request.Token.Trim());
        var passwordHash = passwordHasher.Hash(request.Password);
        var outcome = await tenancyStore.AcceptInvitationByTokenHashAsync(
            tokenHash,
            request.FullName.Trim(),
            passwordHash,
            request.TermsVersion.Trim(),
            request.PrivacyVersion.Trim(),
            clientContext.IpAddress,
            clock.GetUtcNow(),
            cancellationToken);

        if (!outcome.Succeeded || outcome.UserId is null || outcome.OrganizationId is null)
        {
            return Error.Validation(outcome.ErrorCode ?? ErrorCodes.Invitation.Invalid, "This invitation cannot be used.");
        }

        return new AcceptedInvitationDto(outcome.UserId.Value.Value, outcome.OrganizationId.Value.Value);
    }
}
