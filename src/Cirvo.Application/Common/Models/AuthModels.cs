using Cirvo.Domain.Common.Identifiers;
using Cirvo.Domain.Enums;

namespace Cirvo.Application.Common.Models;

public sealed record AccessTokenSubject(
    UserId UserId,
    UserSessionId SessionId,
    OrganizationId? OrganizationId,
    IReadOnlyList<string> Permissions);

public sealed record IssuedAccessToken(
    string Token,
    DateTimeOffset ExpiresAt,
    int ExpiresInSeconds);

public sealed record ResetTokenPayload(
    UserId UserId,
    OtpChallengeId ChallengeId);

public sealed record ActiveMembershipInfo(
    OrganizationId OrganizationId,
    MemberId MemberId,
    RoleId RoleId,
    MembershipStatus MembershipStatus,
    int SessionTimeoutMinutes);

public sealed record MemberUserInfo(
    MemberId MemberId,
    UserId UserId,
    OrganizationId OrganizationId,
    string PhoneE164);
