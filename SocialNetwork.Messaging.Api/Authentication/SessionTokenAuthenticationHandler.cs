using System.Security.Claims;
using System.Text.Encodings.Web;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using SocialNetwork.Messaging.Services.Abstractions.Integration;
using SocialNetwork.Messaging.Services.Exceptions;

namespace SocialNetwork.Messaging.Api.Authentication;

public sealed class SessionTokenAuthenticationHandler : AuthenticationHandler<AuthenticationSchemeOptions>
{
    public const string SchemeName = "SessionToken";

    public const string SuperAdminRole = AuthenticatedUser.SuperAdminRole;

    public const string MustChangePasswordClaim = "must_change_password";

    private const string BearerPrefix = "Bearer ";

    private const string ValidationUnavailableItem = "SocialNetwork.Messaging.SessionValidationUnavailable";

    private const string RetryAfterSeconds = "5";

    private readonly IAccessTokenValidator _validator;

    public SessionTokenAuthenticationHandler(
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
        catch (DependencyUnavailableException ex)
        {
            Logger.LogWarning("The session could not be validated: {Reason}", ex.Message);
            Context.Items[ValidationUnavailableItem] = true;
            return AuthenticateResult.Fail("The session could not be validated because the Auth service is unavailable.");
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

    protected override async Task HandleChallengeAsync(AuthenticationProperties properties)
    {
        if (!Context.Items.ContainsKey(ValidationUnavailableItem))
        {
            await base.HandleChallengeAsync(properties);
            return;
        }

        Response.StatusCode = StatusCodes.Status503ServiceUnavailable;
        Response.Headers.RetryAfter = RetryAfterSeconds;

        var problemDetails = Context.RequestServices.GetRequiredService<IProblemDetailsService>();
        await problemDetails.TryWriteAsync(new ProblemDetailsContext
        {
            HttpContext = Context,
            ProblemDetails = new ProblemDetails
            {
                Status = StatusCodes.Status503ServiceUnavailable,
                Title = "Service unavailable",
                Detail = "The session could not be validated right now. Try again shortly."
            }
        });
    }
}
