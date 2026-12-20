namespace Cirvo.Application.Common.Interfaces;

/// <summary>Request needs a permission (checked server-side by AuthorizationBehavior, SRS §3).</summary>
public interface IRequirePermission
{
    string Permission { get; }
}
