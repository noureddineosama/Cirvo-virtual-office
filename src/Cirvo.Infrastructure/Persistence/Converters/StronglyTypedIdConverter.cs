using System.Linq.Expressions;
using Cirvo.Domain.Common.Identifiers;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;

namespace Cirvo.Infrastructure.Persistence.Converters;

/// <summary>Stores any <see cref="IStronglyTypedId"/> struct as a PostgreSQL <c>uuid</c>.</summary>
public sealed class StronglyTypedIdConverter<TId>() : ValueConverter<TId, Guid>(ToProvider(), FromProvider())
    where TId : struct, IStronglyTypedId
{
    private static Expression<Func<TId, Guid>> ToProvider() => id => id.Value;

    private static Expression<Func<Guid, TId>> FromProvider()
    {
        var guid = Expression.Parameter(typeof(Guid), "value");
        var ctor = typeof(TId).GetConstructor([typeof(Guid)])
                   ?? throw new InvalidOperationException($"{typeof(TId)} needs a public (Guid) constructor.");
        return Expression.Lambda<Func<Guid, TId>>(Expression.New(ctor, guid), guid);
    }
}
