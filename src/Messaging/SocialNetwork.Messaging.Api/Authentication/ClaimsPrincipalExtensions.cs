using System.Security.Claims;
using SocialNetwork.Auth.Contracts.Authentication;
using SocialNetwork.Messaging.Services;

namespace SocialNetwork.Messaging.Api.Authentication;

public static class ClaimsPrincipalExtensions
{
    public static Caller ToCaller(this ClaimsPrincipal principal)
    {
        var id = principal.FindFirstValue(AuthClaimNames.Subject);

        if (!Guid.TryParse(id, out var userId))
        {
            throw new InvalidOperationException("The authenticated user has no valid user id.");
        }

        return new Caller(userId, principal.IsInRole(RoleNames.SuperAdmin));
    }
}
