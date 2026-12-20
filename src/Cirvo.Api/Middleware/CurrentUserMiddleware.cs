using System.Security.Claims;
using Cirvo.Application.Common.Constants;
using Cirvo.Application.Common.Interfaces;
using Cirvo.Domain.Common.Identifiers;

namespace Cirvo.Api.Middleware;

/// <summary>Copies the validated token's user id and permission claims into the scoped current user. Must run after authentication.</summary>
internal sealed class CurrentUserMiddleware(RequestDelegate next)
{
    public Task InvokeAsync(HttpContext context, ISettableCurrentUser currentUser)
    {
        var principal = context.User;
        if (principal.Identity?.IsAuthenticated == true
            && Guid.TryParse(principal.FindFirstValue(AuthClaimTypes.Subject) ?? principal.FindFirstValue(ClaimTypes.NameIdentifier), out var id)
            && id != Guid.Empty)
        {
            UserSessionId? sessionId = Guid.TryParse(principal.FindFirstValue(AuthClaimTypes.SessionId), out var sid) && sid != Guid.Empty
                ? new UserSessionId(sid)
                : null;
            currentUser.Set(new UserId(id), principal.FindAll(AuthClaimTypes.Permission).Select(c => c.Value), sessionId);
        }

        return next(context);
    }
}
