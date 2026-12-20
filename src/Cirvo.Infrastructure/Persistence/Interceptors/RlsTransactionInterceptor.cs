using System.Data.Common;
using Cirvo.Application.Common.Interfaces;
using Cirvo.Infrastructure.Persistence.Rls;
using Microsoft.EntityFrameworkCore.Diagnostics;

namespace Cirvo.Infrastructure.Persistence.Interceptors;

/// <summary>
/// Issues <c>set_config('app.tenant_id', @tenant, true)</c> as the first statement of every transaction.
/// <c>is_local = true</c> scopes the value to the transaction: it cannot leak to the next request on a pooled
/// connection (PgBouncer transaction mode). Without a tenant the value is empty ⇒ RLS returns zero rows.
/// </summary>
public sealed class RlsTransactionInterceptor(ITenantContext tenantContext) : DbTransactionInterceptor
{
    public override async ValueTask<DbTransaction> TransactionStartedAsync(
        DbConnection connection, TransactionEndEventData eventData, DbTransaction result, CancellationToken cancellationToken = default)
    {
        await ApplyAsync(connection, result, cancellationToken);
        return result;
    }

    public override DbTransaction TransactionStarted(DbConnection connection, TransactionEndEventData eventData, DbTransaction result)
    {
        ApplyAsync(connection, result, CancellationToken.None).GetAwaiter().GetResult();
        return result;
    }

    public override async ValueTask<DbTransaction> TransactionUsedAsync(
        DbConnection connection, TransactionEventData eventData, DbTransaction result, CancellationToken cancellationToken = default)
    {
        await ApplyAsync(connection, result, cancellationToken);
        return result;
    }

    public override DbTransaction TransactionUsed(DbConnection connection, TransactionEventData eventData, DbTransaction result)
    {
        ApplyAsync(connection, result, CancellationToken.None).GetAwaiter().GetResult();
        return result;
    }

    private async Task ApplyAsync(DbConnection connection, DbTransaction transaction, CancellationToken cancellationToken)
    {
        await using var command = connection.CreateCommand();
        command.Transaction = transaction;
        command.CommandText = "SELECT set_config(@name, @value, true)";

        var name = command.CreateParameter();
        name.ParameterName = "name";
        name.Value = RlsSql.TenantSetting;
        command.Parameters.Add(name);

        var value = command.CreateParameter();
        value.ParameterName = "value";
        value.Value = tenantContext.TenantId?.Value.ToString() ?? string.Empty;
        command.Parameters.Add(value);

        await command.ExecuteScalarAsync(cancellationToken);
    }
}
