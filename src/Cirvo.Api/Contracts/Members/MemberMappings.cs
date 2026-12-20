using Cirvo.Application.Features.Members;
using Cirvo.Domain.Common.Identifiers;

namespace Cirvo.Api.Contracts.Members;

/// <summary>Compile-time request DTO mappings for <see cref="Controllers.MembersController"/>.</summary>
internal static class MemberMappings
{
    public static RevokeMemberSessionsCommand ToCommand(this RevokeMemberSessionsRequest request, Guid memberId) =>
        new(new MemberId(memberId), request.Reason);

    public static AdminChangeMemberPhoneCommand ToCommand(this AdminChangeMemberPhoneRequest request, Guid memberId) =>
        new(new MemberId(memberId), request.NewPhoneE164, request.Reason);

    public static ChangeMemberRoleCommand ToCommand(this ChangeMemberRoleRequest request, Guid memberId) =>
        new(new MemberId(memberId), request.RoleCode);

    public static SuspendMemberCommand ToCommand(this SuspendMemberRequest? request, Guid memberId) =>
        new(new MemberId(memberId), request?.Reason);

    public static BulkInviteMembersCommand ToCommand(this BulkInviteMembersRequest request) =>
        new(request.Phones, request.RoleCode, request.TeamId is { } tid ? new TeamId(tid) : null, request.ExpiresInDays);

    public static AcceptInvitationCommand ToCommand(this AcceptInvitationRequest request) =>
        new(request.Token, request.FullName, request.Password, request.TermsVersion, request.PrivacyVersion);
}
