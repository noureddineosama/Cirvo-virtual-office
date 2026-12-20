using Cirvo.Application.Common.Interfaces;
using Cirvo.Domain.Platform.Entities;
using Cirvo.Domain.Results;
using FluentValidation;

namespace Cirvo.Application.Features.Public;

internal sealed class SubmitContactLeadCommandHandler(
    IPlatformStore platformStore,
    IPhoneNumberParser phoneParser,
    IClientRequestContext clientContext,
    IRateLimiter rateLimiter) : ICommandHandler<SubmitContactLeadCommand, Guid>
{
    public async Task<Result<Guid>> Handle(SubmitContactLeadCommand request, CancellationToken cancellationToken)
    {
        var ipKey = string.IsNullOrWhiteSpace(clientContext.IpAddress) ? "unknown" : clientContext.IpAddress.Trim();
        var limit = await rateLimiter.TryAcquireAsync($"public:contact:ip:{ipKey}", 10, TimeSpan.FromMinutes(15), cancellationToken);
        if (!limit.Allowed)
        {
            return Error.TooManyRequests(ErrorCodes.RateLimit.Exceeded, "Too many requests.", Math.Max(1, (int)Math.Ceiling(limit.RetryAfter.TotalSeconds)));
        }

        if (!phoneParser.TryParseE164(request.PhoneE164, out var phoneE164, out _))
        {
            return Error.Validation(ErrorCodes.Validation.Failed, "Phone number must be valid E.164.", new Dictionary<string, string[]>
            {
                ["phoneE164"] = ["Phone number must be a valid E.164 number."]
            });
        }

        var lead = ContactLead.Receive(request.Name.Trim(), request.Organization?.Trim(), phoneE164, request.Email?.Trim(), request.TeamSizeBand?.Trim(), request.Message.Trim());
        platformStore.AddContactLead(lead);
        await platformStore.SaveChangesAsync(cancellationToken);
        return lead.Id.Value;
    }
}
