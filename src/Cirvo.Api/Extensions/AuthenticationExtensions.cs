using System.Security.Claims;
using System.Text;
using Cirvo.Application.Common.Constants;
using Cirvo.Application.Common.Interfaces;
using Cirvo.Domain.Common.Identifiers;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;

namespace Cirvo.Api.Extensions;

/// <summary>Bearer-token validation with instant session-revocation enforcement via <see cref="ISessionValidator"/>.</summary>
internal static class AuthenticationExtensions
{
    private const int MinimumSigningKeyLength = 32;
    private const string DevelopmentSigningKey = "development-only-signing-key-not-for-production-0123456789";

    public static IServiceCollection AddJwtAuthentication(this IServiceCollection services, IConfiguration configuration, IHostEnvironment environment)
    {
        var jwt = configuration.GetSection("Jwt");
        var signingKey = ResolveSigningKey(jwt["SigningKey"], environment);

        services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme).AddJwtBearer(options =>
        {
            options.TokenValidationParameters = new TokenValidationParameters
            {
                ValidIssuer = jwt["Issuer"],
                ValidAudience = jwt["Audience"],
                IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(signingKey)),
                ValidateIssuerSigningKey = true,
                ClockSkew = TimeSpan.FromSeconds(30),
            };
            options.MapInboundClaims = false;
            options.Events = new JwtBearerEvents
            {
                OnTokenValidated = async context =>
                {
                    var sidClaim = context.Principal?.FindFirstValue(AuthClaimTypes.SessionId);
                    if (string.IsNullOrEmpty(sidClaim))
                    {
                        return;
                    }

                    if (!Guid.TryParse(sidClaim, out var sid) || sid == Guid.Empty)
                    {
                        context.Fail("Invalid session claim.");
                        return;
                    }

                    var validator = context.HttpContext.RequestServices.GetRequiredService<ISessionValidator>();
                    if (!await validator.IsSessionActiveAsync(new UserSessionId(sid), context.HttpContext.RequestAborted))
                    {
                        context.Fail("Session has been revoked or expired.");
                    }
                },
            };
        });
        services.AddAuthorization();
        return services;
    }

    /// <summary>Fails closed: a missing or short key must never fall back to a guessable default outside a developer machine.</summary>
    private static string ResolveSigningKey(string? configured, IHostEnvironment environment)
    {
        if (!string.IsNullOrWhiteSpace(configured) && configured.Length >= MinimumSigningKeyLength)
        {
            return configured;
        }

        if (!environment.IsDevelopment())
        {
            throw new InvalidOperationException($"Jwt:SigningKey must be configured (at least {MinimumSigningKeyLength} characters) from the secret store.");
        }

        return DevelopmentSigningKey;
    }
}
