using Cirvo.Application.Common.Interfaces;
using Cirvo.Domain.Identity;
using Cirvo.Domain.Platform.Entities;
using Cirvo.Domain.Results;
using FluentValidation;

namespace Cirvo.Application.Features.Public;

internal sealed class SubmitCompanyRegistrationCommandHandler(
    IPlatformStore platformStore,
    IPhoneNumberParser phoneParser,
    IPasswordHasher passwordHasher,
    IClientRequestContext clientContext,
    IRateLimiter rateLimiter,
    TimeProvider clock) : ICommandHandler<SubmitCompanyRegistrationCommand, Guid>
{
    public async Task<Result<Guid>> Handle(SubmitCompanyRegistrationCommand request, CancellationToken cancellationToken)
    {
        var ipKey = string.IsNullOrWhiteSpace(clientContext.IpAddress) ? "unknown" : clientContext.IpAddress.Trim();
        var limit = await rateLimiter.TryAcquireAsync($"public:reg:ip:{ipKey}", 10, TimeSpan.FromMinutes(15), cancellationToken);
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

        var passwordHash = passwordHasher.Hash(request.Password);
        var entity = CompanyRegistrationRequest.Submit(
            request.CompanyName.Trim(),
            request.ApplicantName.Trim(),
            phoneE164,
            passwordHash,
            request.StudentCountBand.Trim(),
            request.TermsVersion.Trim(),
            clock.GetUtcNow());

        platformStore.AddRegistration(entity);
        await platformStore.SaveChangesAsync(cancellationToken);
        return entity.Id.Value;
    }
}
