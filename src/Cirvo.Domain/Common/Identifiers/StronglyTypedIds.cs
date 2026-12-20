namespace Cirvo.Domain.Common.Identifiers;

/// <summary>Marker for strongly-typed GUID identifiers (UUIDv7, time-ordered).</summary>
public interface IStronglyTypedId
{
    Guid Value { get; }
}

public readonly record struct TenantId(Guid Value) : IStronglyTypedId
{
    public static TenantId New() => new(Guid.CreateVersion7());

    public override string ToString() => Value.ToString();
}

/// <summary>The tenant is the Organization (SRS §11); this converts between the two views of the same id.</summary>
public readonly record struct OrganizationId(Guid Value) : IStronglyTypedId
{
    public static OrganizationId New() => new(Guid.CreateVersion7());

    public TenantId ToTenantId() => new(Value);

    public override string ToString() => Value.ToString();
}

public readonly record struct UserId(Guid Value) : IStronglyTypedId
{
    public static UserId New() => new(Guid.CreateVersion7());

    public override string ToString() => Value.ToString();
}
