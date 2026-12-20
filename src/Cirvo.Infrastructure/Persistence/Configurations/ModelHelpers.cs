using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Cirvo.Infrastructure.Persistence.Configurations;

internal static class ModelHelpers
{
    /// <summary>
    /// Foreign key to another tenant-owned table. It is composite (tenant_id, fk) → (tenant_id, id) so a row can never
    /// reference another tenant's row at the schema level (roadmap §4).
    /// </summary>
    public static EntityTypeBuilder<T> TenantFk<T>(this EntityTypeBuilder<T> builder, Type principal, string foreignKeyProperty, bool optional = false)
        where T : class
    {
        builder.HasOne(principal, null)
            .WithMany()
            .HasForeignKey("TenantId", foreignKeyProperty)
            .HasPrincipalKey("TenantId", "Id")
            .IsRequired(!optional)
            .OnDelete(DeleteBehavior.Restrict);
        return builder;
    }

    /// <summary>Foreign key to a platform-scope table (users, roles, plans, organizations): single column.</summary>
    public static EntityTypeBuilder<T> GlobalFk<T>(this EntityTypeBuilder<T> builder, Type principal, string foreignKeyProperty, bool optional = false)
        where T : class
    {
        builder.HasOne(principal, null)
            .WithMany()
            .HasForeignKey(foreignKeyProperty)
            .HasPrincipalKey("Id")
            .IsRequired(!optional)
            .OnDelete(DeleteBehavior.Restrict);
        return builder;
    }

    /// <summary>Tenant foreign key with a reference navigation on the child and (optionally) a collection navigation on the parent.</summary>
    public static EntityTypeBuilder<TChild> TenantFk<TChild, TParent>(
        this EntityTypeBuilder<TChild> builder,
        string foreignKeyProperty,
        Expression<Func<TChild, TParent?>> parent,
        Expression<Func<TParent, IEnumerable<TChild>?>>? children = null,
        bool optional = false)
        where TChild : class
        where TParent : class
    {
        var reference = builder.HasOne(parent);
        var relationship = children is null ? reference.WithMany() : reference.WithMany(children);
        relationship
            .HasForeignKey("TenantId", foreignKeyProperty)
            .HasPrincipalKey("TenantId", "Id")
            .IsRequired(!optional)
            .OnDelete(DeleteBehavior.Restrict);
        return builder;
    }

    /// <summary>Platform-scope foreign key with navigations (see <see cref="TenantFk{TChild,TParent}"/>).</summary>
    public static EntityTypeBuilder<TChild> GlobalFk<TChild, TParent>(
        this EntityTypeBuilder<TChild> builder,
        string foreignKeyProperty,
        Expression<Func<TChild, TParent?>> parent,
        Expression<Func<TParent, IEnumerable<TChild>?>>? children = null,
        bool optional = false)
        where TChild : class
        where TParent : class
    {
        var reference = builder.HasOne(parent);
        var relationship = children is null ? reference.WithMany() : reference.WithMany(children);
        relationship
            .HasForeignKey(foreignKeyProperty)
            .HasPrincipalKey("Id")
            .IsRequired(!optional)
            .OnDelete(DeleteBehavior.Restrict);
        return builder;
    }
}
