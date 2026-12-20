using Cirvo.Application.Common.Interfaces;
using Cirvo.Application.Common.Models;
using Cirvo.Domain.Common.Identifiers;
using Cirvo.Domain.Enums;
using Cirvo.Domain.Identity;
using Cirvo.Domain.Identity.Entities;
using Cirvo.Infrastructure.Identity;
using Cirvo.Infrastructure.Sms;
using FluentAssertions;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Options;
using Microsoft.Extensions.Time.Testing;
using NSubstitute;

namespace Cirvo.Tests;

public class IdentityDomainTests
{
    [Theory]
    [InlineData(null, false)]
    [InlineData("", false)]
    [InlineData("short11char", false)]
    [InlineData("exactly12chr", true)]
    [InlineData("a-very-strong-passphrase-2026!", true)]
    public void Password_policy_requires_at_least_12_characters(string? password, bool expected) =>
        PasswordPolicy.IsSatisfied(password).Should().Be(expected);

    [Fact]
    public void Argon2_hasher_hashes_with_pepper_verifies_and_rejects_wrong_password()
    {
        var hasher = new Argon2PasswordHasher(Options.Create(new AuthCryptoOptions
        {
            PasswordPepper = new string('a', 32),
            Argon2MemoryKiB = 8192,
            Argon2Iterations = 2,
            Argon2Parallelism = 1,
        }));

        var hash = hasher.Hash("CorrectHorseBatteryStaple!");
        hash.Should().StartWith("$argon2id$v=19$");
        hasher.Verify("CorrectHorseBatteryStaple!", hash).Should().BeTrue();
        hasher.Verify("WrongHorseBatteryStaple!", hash).Should().BeFalse();

        // Different pepper must fail verification.
        var otherPepper = new Argon2PasswordHasher(Options.Create(new AuthCryptoOptions
        {
            PasswordPepper = new string('b', 32),
            Argon2MemoryKiB = 8192,
            Argon2Iterations = 2,
            Argon2Parallelism = 1,
        }));
        otherPepper.Verify("CorrectHorseBatteryStaple!", hash).Should().BeFalse();
    }

    [Theory]
    [InlineData("+201000000001", true, "+201000000001", "EG")]
    [InlineData("01000000001", false, "", "")]
    [InlineData("+14155552671", true, "+14155552671", "US")]
    [InlineData("not-a-phone", false, "", "")]
    public void Phone_parser_validates_strict_e164_and_region(string input, bool expectedValid, string expectedE164, string expectedRegion)
    {
        var parser = new LibPhoneNumberParser();
        var valid = parser.TryParseE164(input, out var e164, out var region);

        valid.Should().Be(expectedValid);
        e164.Should().Be(expectedE164);
        region.Should().Be(expectedRegion);
    }

    [Fact]
    public void Otp_challenge_locks_after_max_attempts_and_tracks_expiry()
    {
        var now = DateTimeOffset.UtcNow;
        var challenge = OtpChallenge.Issue(UserId.New(), "+201000000001", OtpPurpose.PasswordReset, "hash", 5, now, TimeSpan.FromMinutes(5));

        challenge.IsUsable(now).Should().BeTrue();
        for (var i = 0; i < 4; i++)
        {
            challenge.RecordFailedAttempt();
            challenge.Status.Should().Be(OtpStatus.Issued);
        }

        challenge.RecordFailedAttempt();
        challenge.Status.Should().Be(OtpStatus.Locked);
        challenge.IsLocked.Should().BeTrue();
        challenge.IsUsable(now).Should().BeFalse();
        challenge.IsExpired(now.AddMinutes(6)).Should().BeTrue();
    }

    [Fact]
    public void Refresh_token_detects_reuse_after_being_spent_or_revoked()
    {
        var now = DateTimeOffset.UtcNow;
        var token = RefreshToken.Issue(UserSessionId.New(), Guid.CreateVersion7(), "hash", now, now.AddDays(30));

        token.IsReuseCompromise.Should().BeFalse();
        token.MarkUsed(now.AddMinutes(1), RefreshTokenId.New());
        token.IsReuseCompromise.Should().BeTrue();
    }

    [Fact]
    public async Task Guarded_sms_sender_enforces_country_allow_list_and_circuit_breaker()
    {
        var transport = Substitute.For<ISmsTransport>();
        var rateLimiter = Substitute.For<IRateLimiter>();
        rateLimiter.TryAcquireAsync(Arg.Any<string>(), Arg.Any<int>(), Arg.Any<TimeSpan>(), Arg.Any<CancellationToken>())
            .Returns(new RateLimitResult(true, 10, TimeSpan.Zero));
        var clock = new FakeTimeProvider(DateTimeOffset.UtcNow);

        var sender = new GuardedSmsSender(
            transport,
            new LibPhoneNumberParser(),
            rateLimiter,
            clock,
            Options.Create(new SmsOptions
            {
                AllowedRegions = ["EG"],
                CircuitBreakerFailureThreshold = 2,
                CircuitBreakerOpenSeconds = 60,
            }),
            NullLogger<GuardedSmsSender>.Instance);

        // Disallowed region (US) is silently blocked and never hits transport.
        await sender.SendAsync("+14155552671", "hello", TestContext.Current.CancellationToken);
        await transport.DidNotReceive().DeliverAsync(Arg.Any<string>(), Arg.Any<string>(), Arg.Any<CancellationToken>());

        // Consecutive provider failures trip the circuit breaker.
        transport.DeliverAsync(Arg.Any<string>(), Arg.Any<string>(), Arg.Any<CancellationToken>())
            .Returns(Task.FromException(new HttpRequestException("provider down")));

        var act1 = () => sender.SendAsync("+201000000001", "code", TestContext.Current.CancellationToken);
        await act1.Should().ThrowAsync<HttpRequestException>();
        await act1.Should().ThrowAsync<HttpRequestException>();

        // Circuit is now open: fails fast without invoking transport a 3rd time.
        await act1.Should().ThrowAsync<InvalidOperationException>().WithMessage("*circuit breaker*");
        await transport.Received(2).DeliverAsync(Arg.Any<string>(), Arg.Any<string>(), Arg.Any<CancellationToken>());

        // After cooldown elapses, circuit closes and allows retry.
        clock.Advance(TimeSpan.FromSeconds(61));
        transport.DeliverAsync(Arg.Any<string>(), Arg.Any<string>(), Arg.Any<CancellationToken>())
            .Returns(Task.CompletedTask);
        await sender.SendAsync("+201000000001", "code", TestContext.Current.CancellationToken);
        await transport.Received(3).DeliverAsync(Arg.Any<string>(), Arg.Any<string>(), Arg.Any<CancellationToken>());
    }
}
