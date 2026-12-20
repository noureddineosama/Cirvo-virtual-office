namespace Cirvo.Application.Common.Interfaces;

/// <summary>Transaction boundary of one module database. Called only by the TransactionBehavior.</summary>
public interface IUnitOfWork
{
    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);

    /// <summary>Runs <paramref name="action"/> in one DB transaction with the tenant context applied (RLS).</summary>
    Task<T> ExecuteInTransactionAsync<T>(
        Func<CancellationToken, Task<T>> action,
        Func<T, bool>? commitWhen = null,
        CancellationToken cancellationToken = default);
}
