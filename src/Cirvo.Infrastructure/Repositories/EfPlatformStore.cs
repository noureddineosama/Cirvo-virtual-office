using Cirvo.Application.Common.Interfaces;
using Cirvo.Domain.Common.Identifiers;
using Cirvo.Domain.Enums;
using Cirvo.Domain.Identity.Entities;
using Cirvo.Domain.Platform.Entities;
using Cirvo.Domain.Tenancy.Entities;
using Cirvo.Domain.Workspaces.Entities;
using Cirvo.Infrastructure.Persistence.Context;
using Microsoft.EntityFrameworkCore;

namespace Cirvo.Infrastructure.Repositories;

internal sealed class EfPlatformStore(
    AppDbContext db,
    ITenantContextAccessor tenantAccessor,
    RbacSeeder rbacSeeder) : IPlatformStore
{
    public Task<bool> HasPendingRegistrationForPhoneAsync(string phoneE164, CancellationToken cancellationToken = default) =>
        db.Set<CompanyRegistrationRequest>()
            .AsNoTracking()
            .AnyAsync(r => r.PhoneE164 == phoneE164 && r.Status == RegistrationStatus.Pending, cancellationToken);

    public void AddRegistration(CompanyRegistrationRequest request) =>
        db.Set<CompanyRegistrationRequest>().Add(request);

    public Task<CompanyRegistrationRequest?> FindRegistrationByIdAsync(CompanyRegistrationRequestId id, CancellationToken cancellationToken = default) =>
        db.Set<CompanyRegistrationRequest>().FirstOrDefaultAsync(r => r.Id == id, cancellationToken);

    public async Task<IReadOnlyList<CompanyRegistrationRequest>> ListRegistrationsAsync(RegistrationStatus? status, CancellationToken cancellationToken = default)
    {
        var query = db.Set<CompanyRegistrationRequest>().AsNoTracking();
        if (status is { } s)
        {
            query = query.Where(r => r.Status == s);
        }

        return await query.ToListAsync(cancellationToken);
    }

    public async Task<(Organization Organization, User AdminUser)> ProvisionApprovedOrganizationAsync(
        CompanyRegistrationRequest request,
        UserId approvedBy,
        DateTimeOffset now,
        CancellationToken cancellationToken = default)
    {
        await rbacSeeder.EnsureSeededAsync(cancellationToken);

        var adminRole = await db.Set<Role>().FirstAsync(r => r.Code == "OrganizationAdmin", cancellationToken);
        var slugBase = new string(request.CompanyName.ToLowerInvariant().Where(c => char.IsLetterOrDigit(c) || c == '-').ToArray());
        if (string.IsNullOrWhiteSpace(slugBase))
        {
            slugBase = "org";
        }

        var slug = $"{slugBase}-{Guid.CreateVersion7().ToString("N")[..6]}";
        var organization = Organization.Provision(request.CompanyName, slug, "Africa/Cairo", "en", OrganizationStatus.Trial);
        organization.StartTrial(approvedBy, now, now.AddDays(14), request.StudentCountBand);

        var user = await db.Set<User>().FirstOrDefaultAsync(u => u.PhoneE164 == request.PhoneE164, cancellationToken);
        if (user is null)
        {
            user = User.Invite(request.PhoneE164, request.ApplicantName);
            user.Activate(request.PasswordHash, now);
            user.AcceptTerms(request.TermsVersion, request.TermsVersion, request.TermsAcceptedAt, null);
            db.Set<User>().Add(user);
        }
        else if (user.Status == UserStatus.Invited)
        {
            user.Activate(request.PasswordHash, now);
        }

        db.Set<Organization>().Add(organization);
        request.Approve(approvedBy, organization.Id, user.Id, now);

        // Set tenant context BEFORE starting the transaction so RlsTransactionInterceptor sets app.tenant_id!
        tenantAccessor.Set(organization.Id.ToTenantId());
        try
        {
            await using var tx = await db.Database.BeginTransactionAsync(cancellationToken);

            // Persist global Organization and User first so tenant-table FKs to app.organizations(id) are satisfied.
            await db.SaveChangesAsync(cancellationToken);

            var member = OrganizationMember.Add(user.Id, adminRole.Id, MembershipStatus.Active, null);
            member.Activate(now);
            db.Set<OrganizationMember>().Add(member);

            db.Set<OrganizationPolicy>().Add(OrganizationPolicy.Defaults());
            db.Set<AttendancePolicy>().Add(AttendancePolicy.Create(1, now, organization.TimeZoneId));

            var workspace = Workspace.Create("Main Office", "main-office", isDefault: true);
            db.Set<Workspace>().Add(workspace);

            var lobby = Room.Create(workspace.Id, "Lobby", RoomType.Public, 50);
            var lobbyRule = RoomAccessRule.For(lobby.Id, RoomVisibility.Public);
            lobbyRule.Configure(RoomVisibility.Public, guestsAllowed: true, true, true, false, false);

            var meetingRoom = Room.Create(workspace.Id, "Meeting Room", RoomType.Meeting, 20);
            var meetingRule = RoomAccessRule.For(meetingRoom.Id, RoomVisibility.MembersOnly);
            meetingRule.Configure(RoomVisibility.MembersOnly, guestsAllowed: false, true, true, true, false);

            db.Set<Room>().AddRange(lobby, meetingRoom);
            db.Set<RoomAccessRule>().AddRange(lobbyRule, meetingRule);

            await db.SaveChangesAsync(cancellationToken);
            await tx.CommitAsync(cancellationToken);
        }
        finally
        {
            tenantAccessor.Clear();
        }

        return (organization, user);
    }

    public async Task<IReadOnlyList<Organization>> ListOrganizationsAsync(OrganizationStatus? status, string? search, CancellationToken cancellationToken = default)
    {
        var query = db.Set<Organization>().AsNoTracking();
        if (status is { } s)
        {
            query = query.Where(o => o.Status == s);
        }

        if (!string.IsNullOrWhiteSpace(search))
        {
            var term = search.Trim();
            query = query.Where(o => EF.Functions.ILike(o.Name, $"%{term}%") || EF.Functions.ILike(o.Slug, $"%{term}%"));
        }

        return await query.ToListAsync(cancellationToken);
    }

    public Task<Organization?> FindOrganizationByIdAsync(OrganizationId id, CancellationToken cancellationToken = default) =>
        db.Set<Organization>().FirstOrDefaultAsync(o => o.Id == id, cancellationToken);

    public async Task<IReadOnlyList<PlatformSetting>> ListSettingsAsync(CancellationToken cancellationToken = default) =>
        await db.Set<PlatformSetting>().AsNoTracking().OrderBy(s => s.Key).ToListAsync(cancellationToken);

    public Task<PlatformSetting?> FindSettingAsync(string key, CancellationToken cancellationToken = default) =>
        db.Set<PlatformSetting>().FirstOrDefaultAsync(s => s.Key == key, cancellationToken);

    public void AddSetting(PlatformSetting setting) => db.Set<PlatformSetting>().Add(setting);

    public void AddSupportGrant(SupportAccessGrant grant) => db.Set<SupportAccessGrant>().Add(grant);

    public void AddContactLead(ContactLead lead) => db.Set<ContactLead>().Add(lead);

    public void AddSalesLead(SalesLead lead) => db.Set<SalesLead>().Add(lead);

    public async Task<IReadOnlyList<HelpArticle>> ListPublishedHelpArticlesAsync(string? language, string? category, CancellationToken cancellationToken = default)
    {
        var query = db.Set<HelpArticle>().AsNoTracking().Where(a => a.Status == HelpArticleStatus.Published);
        if (!string.IsNullOrWhiteSpace(language))
        {
            query = query.Where(a => a.Language == language.Trim());
        }

        if (!string.IsNullOrWhiteSpace(category))
        {
            query = query.Where(a => a.Category == category.Trim());
        }

        return await query.ToListAsync(cancellationToken);
    }

    public Task SaveChangesAsync(CancellationToken cancellationToken = default) =>
        db.SaveChangesAsync(cancellationToken);
}
