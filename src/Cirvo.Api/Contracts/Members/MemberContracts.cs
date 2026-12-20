namespace Cirvo.Api.Contracts.Members;

public sealed record RevokeMemberSessionsRequest(string Reason);

public sealed record AdminChangeMemberPhoneRequest(string NewPhoneE164, string Reason);

public sealed record ChangeMemberRoleRequest(string RoleCode);

public sealed record SuspendMemberRequest(string? Reason = null);

public sealed record BulkInviteMembersRequest(
    IReadOnlyList<string> Phones,
    string RoleCode,
    Guid? TeamId = null,
    int ExpiresInDays = 7);

public sealed record AcceptInvitationRequest(
    string Token,
    string FullName,
    string Password,
    string TermsVersion,
    string PrivacyVersion);
