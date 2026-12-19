namespace Cirvo.Domain.Abstractions;

/// <summary>Tenant-owned entity. TenantId is set by the TenantInterceptor and immutable after insert.</summary>
public interface ITenantScoped
{
    Guid TenantId { get; set; }
}

public interface IAuditable
{
    DateTimeOffset CreatedAt { get; set; }

    Guid? CreatedBy { get; set; }

    DateTimeOffset? UpdatedAt { get; set; }

    Guid? UpdatedBy { get; set; }
}

public interface ISoftDeletable
{
    bool IsDeleted { get; set; }

    DateTimeOffset? DeletedAt { get; set; }

    Guid? DeletedBy { get; set; }
}
