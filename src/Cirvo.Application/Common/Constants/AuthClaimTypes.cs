namespace Cirvo.Application.Common.Constants;

/// <summary>Names of the JWT claims the system reads. One place, so a rename cannot leave a stale string literal behind.</summary>
public static class AuthClaimTypes
{
    public const string Subject = "sub";
    public const string OrganizationId = "org_id";
    public const string SessionId = "sid";
    public const string JwtId = "jti";
    public const string Permission = "permission";
}
