namespace Cirvo.Domain.Common;

/// <summary>Tenant-owned entity. TenantId is set by the TenantInterceptor and immutable after insert.</summary>
public interface ITenantScoped
{
    Guid TenantId { get; set; }
}
