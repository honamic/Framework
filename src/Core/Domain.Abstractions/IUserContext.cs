namespace Honamic.Framework.Domain;

/// <summary>
/// Who is acting in the current request.
///
/// Deliberately narrow: it answers identity, not entitlement. Roles and permissions are a
/// question for the authorization module, and reading them from the token would make the
/// answer stale the moment access changes. Claim-shaped accessors are likewise absent so
/// modules cannot grow a dependency on how the caller was authenticated.
/// </summary>
public interface IUserContext
{
    long? GetCurrentUserIdAsNumber();

    string? GetCurrentUserId();

    string? GetCurrentUsername();

    /// <summary>
    /// Identifies the sign-in this request belongs to, when the authentication provider
    /// tracks sessions. Null for callers authenticated without one, such as API keys.
    /// </summary>
    long? GetCurrentSessionId();
}
