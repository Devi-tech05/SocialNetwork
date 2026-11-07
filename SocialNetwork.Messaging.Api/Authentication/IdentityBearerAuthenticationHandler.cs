using System.Security.Claims;
using System.Text.Encodings.Web;
using Microsoft.AspNetCore.Authentication;
using Microsoft.Extensions.Options;
using SocialNetwork.Messaging.Services.Exceptions;

namespace SocialNetwork.Messaging.Api.Authentication;

public sealed class IdentityBearerAuthenticationHandler : AuthenticationHandler<AuthenticationSchemeOptions>
{
    public const string SchemeName = "IdentityBearer";

    public const string SuperAdminRole = "SuperAdmin";

    public const string MustChangePasswordClaim = "must_change_password";

    private const string BearerPrefix = "Bearer ";

    private readonly IAccessTokenValidator _validator;

    public IdentityBearerAuthenticationHandler(
        IOptionsMonitor<AuthenticationSchemeOptions> options,
        ILoggerFactory logger,
        UrlEncoder encoder,
        IAccessTokenValidator validator)
        : base(options, logger, encoder)
    {
        _validator = validator;
    }

    protected override async Task<AuthenticateResult> HandleAuthenticateAsync()
    {
        string? header = Request.Headers.Authorization;

        if (header is null || !header.StartsWith(BearerPrefix, StringComparison.OrdinalIgnoreCase))
        {
            return AuthenticateResult.NoResult();
        }

        var token = header[BearerPrefix.Length..].Trim();
        if (token.Length == 0)
        {
            return AuthenticateResult.Fail("The bearer token is empty.");
        }

        AuthenticatedUser? user;
        try
        {
            user = await _validator.ValidateAsync(token, Context.RequestAborted);
        }
        catch (DependencyUnavailableException)
        {
            Logger.LogWarning("The Auth service could not validate an access token; the request is rejected.");
            return AuthenticateResult.Fail("The session could not be validated.");
        }

        if (user is null)
        {
            return AuthenticateResult.Fail("The session is invalid, expired or revoked.");
        }

        var claims = new List<Claim> { new(ClaimTypes.NameIdentifier, user.UserId.ToString()) };

        if (user.IsSuperAdmin)
        {
            claims.Add(new Claim(ClaimTypes.Role, SuperAdminRole));
        }

        if (user.MustChangePassword)
        {
            claims.Add(new Claim(MustChangePasswordClaim, "true"));
        }

        var principal = new ClaimsPrincipal(new ClaimsIdentity(claims, SchemeName));
        return AuthenticateResult.Success(new AuthenticationTicket(principal, SchemeName));
    }
}
