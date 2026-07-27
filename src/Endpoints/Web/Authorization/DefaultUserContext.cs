using Honamic.Framework.Domain;
using Microsoft.AspNetCore.Http;
using System.Security.Claims;

namespace Honamic.Framework.Endpoints.Web.Authorization;

public class DefaultUserContext : IUserContext
{
    /// <summary>
    /// Claim carrying the session id. Kept here rather than in the authentication module so
    /// any provider that tracks sessions can populate it under the same name.
    /// </summary>
    public const string SessionIdClaimType = "sid";

    protected readonly IHttpContextAccessor _httpContext;

    public DefaultUserContext(IHttpContextAccessor httpContext)
    {
        _httpContext = httpContext;
    }

    public virtual string? GetCurrentUserId()
    {
        return GetUserId(_httpContext.HttpContext?.User);
    }

    public virtual long? GetCurrentUserIdAsNumber()
    {
        var currentUserId = GetUserId(_httpContext.HttpContext?.User);

        if (long.TryParse(currentUserId, out var userId))
            return userId;

        return null;
    }

    public virtual string? GetCurrentUsername()
    {
        return GetClaimValue(ClaimTypes.Name);
    }

    public virtual long? GetCurrentSessionId()
    {
        if (long.TryParse(GetClaimValue(SessionIdClaimType), out var sessionId))
            return sessionId;

        return null;
    }

    // Not part of IUserContext: reading arbitrary claims is an implementation detail of this
    // provider, and exposing it would let modules depend on how the caller was authenticated.
    protected string? GetClaimValue(string claimType)
    {
        var userIdentity = _httpContext.HttpContext?.User;

        return userIdentity?.Claims
            .Where(c => c.Type == claimType)
            .Select(c => c.Value)
            .FirstOrDefault();
    }

    private string? GetUserId(ClaimsPrincipal? user)
    {
        if (user == null)
            return null;

        var userIdClaim = user.FindFirst(ClaimTypes.NameIdentifier) ?? user.FindFirst("sub");

        if (userIdClaim != null)
            return userIdClaim.Value;

        return null;
    }
}
