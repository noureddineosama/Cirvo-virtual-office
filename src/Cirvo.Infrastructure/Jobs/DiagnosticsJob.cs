using Cirvo.Application.Common.Interfaces;
using Cirvo.Domain.Enums;

namespace Cirvo.Infrastructure.Jobs;

/// <summary>Proves the job pipeline end to end: runs in the tenant it was enqueued from and writes an audit entry under RLS.</summary>
public sealed class DiagnosticsJob(IAuditTrail audit, IUnitOfWork unitOfWork)
{
    public Task RunAsync(string note) =>
        unitOfWork.ExecuteInTransactionAsync(
            async ct =>
            {
                audit.Record(AuditCategory.System, "job.diagnostics", reason: note);
                await unitOfWork.SaveChangesAsync(ct);
                return true;
            },
            commitWhen: null,
            CancellationToken.None);
}
