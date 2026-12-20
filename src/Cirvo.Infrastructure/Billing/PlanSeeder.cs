using Cirvo.Application.Common.Constants;
using Cirvo.Domain.Billing.Entities;
using Cirvo.Infrastructure.Persistence.Context;
using Microsoft.EntityFrameworkCore;

namespace Cirvo.Infrastructure.Billing;

/// <summary>Idempotently seeds the three pilot catalogue plans (Starter $0, Academy $8, Institution $14 per seat).</summary>
public sealed class PlanSeeder(AppDbContext db)
{
    public const string StarterCode = "starter";
    public const string AcademyCode = "academy";
    public const string InstitutionCode = "institution";

    public async Task SeedAsync(CancellationToken cancellationToken = default)
    {
        var existingCodes = await db.Set<Plan>()
            .Select(p => p.Code)
            .ToListAsync(cancellationToken);

        var known = new HashSet<string>(existingCodes, StringComparer.OrdinalIgnoreCase);

        if (!known.Contains(StarterCode))
        {
            var starter = Plan.Define(StarterCode, "Starter", pricePerSeatMinor: 0, currency: "USD");
            starter.AddLimit(PlanFeatureKeys.MaxSeats, 15);
            starter.AddLimit(PlanFeatureKeys.MaxSpaces, 2);
            starter.AddLimit(PlanFeatureKeys.RecordingStorageGb, 5);
            starter.AddLimit(PlanFeatureKeys.GuestMinutesPerMonth, 300);
            starter.AddFlag(PlanFeatureKeys.RecordingsEnabled, false);
            starter.AddFlag(PlanFeatureKeys.CsvExportEnabled, true);
            starter.AddFlag(PlanFeatureKeys.ScheduledReportsEnabled, false);
            starter.AddFlag(PlanFeatureKeys.CustomMapsEnabled, false);
            db.Set<Plan>().Add(starter);
        }

        if (!known.Contains(AcademyCode))
        {
            var academy = Plan.Define(AcademyCode, "Academy", pricePerSeatMinor: 800, currency: "USD");
            academy.AddLimit(PlanFeatureKeys.MaxSeats, 60);
            academy.AddLimit(PlanFeatureKeys.MaxSpaces, 10);
            academy.AddLimit(PlanFeatureKeys.RecordingStorageGb, 100);
            academy.AddLimit(PlanFeatureKeys.GuestMinutesPerMonth, 5_000);
            academy.AddFlag(PlanFeatureKeys.RecordingsEnabled, true);
            academy.AddFlag(PlanFeatureKeys.CsvExportEnabled, true);
            academy.AddFlag(PlanFeatureKeys.ScheduledReportsEnabled, true);
            academy.AddFlag(PlanFeatureKeys.CustomMapsEnabled, true);
            db.Set<Plan>().Add(academy);
        }

        if (!known.Contains(InstitutionCode))
        {
            var institution = Plan.Define(InstitutionCode, "Institution", pricePerSeatMinor: 1400, currency: "USD");
            institution.AddLimit(PlanFeatureKeys.MaxSeats, null); // unlimited
            institution.AddLimit(PlanFeatureKeys.MaxSpaces, null); // unlimited
            institution.AddLimit(PlanFeatureKeys.RecordingStorageGb, 1_000);
            institution.AddLimit(PlanFeatureKeys.GuestMinutesPerMonth, 50_000);
            institution.AddFlag(PlanFeatureKeys.RecordingsEnabled, true);
            institution.AddFlag(PlanFeatureKeys.CsvExportEnabled, true);
            institution.AddFlag(PlanFeatureKeys.ScheduledReportsEnabled, true);
            institution.AddFlag(PlanFeatureKeys.CustomMapsEnabled, true);
            db.Set<Plan>().Add(institution);
        }

        if (db.ChangeTracker.HasChanges())
        {
            await db.SaveChangesAsync(cancellationToken);
        }
    }
}
