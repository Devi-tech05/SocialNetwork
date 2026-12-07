using Microsoft.AspNetCore.Mvc;
using SocialNetwork.Auth.Api.Authentication;
using SocialNetwork.Auth.Contracts.Requests;
using SocialNetwork.Auth.Contracts.Responses;
using SocialNetwork.Auth.Services.Interfaces;
using SocialNetwork.Auth.Services.Models;

namespace SocialNetwork.Auth.Api.Controllers;

[ApiController]
[Route("api/auth")]
public class AuthController(IRegistrationService registrationService, IAuthService authService) : ControllerBase
{
    [HttpPost("register")]
    public async Task<IActionResult> Register(RegisterRequest request, CancellationToken ct)
    {
        var response = await registrationService.RegisterAsync(request, ct);

        return StatusCode(StatusCodes.Status202Accepted, response);
    }

    [HttpPost("verify-email")]
    public async Task<IActionResult> VerifyEmail(VerifyEmailRequest request, CancellationToken ct)
    {
        var result = await registrationService.ConfirmEmailAsync(request, ct);

        return Ok(SignIn(result));
    }

    [HttpPost("resend-code")]
    public async Task<IActionResult> ResendCode(ResendCodeRequest request, CancellationToken ct)
    {
        await registrationService.ResendCodeAsync(request, ct);

        return NoContent();
    }

    [HttpPost("login")]
    public async Task<IActionResult> Login(LoginRequest request, CancellationToken ct)
    {
        var result = await authService.LoginAsync(request, ct);

        return Ok(SignIn(result));
    }

    [HttpPost("logout")]
    public async Task<IActionResult> Logout(CancellationToken ct)
    {
        await authService.LogoutAsync(SessionCookie.Read(Request), ct);
        SessionCookie.Delete(Response);

        return NoContent();
    }

    [HttpGet("me")]
    public async Task<IActionResult> Me(CancellationToken ct)
    {
        var response = await authService.GetMeAsync(SessionCookie.Read(Request), ct);

        return Ok(response);
    }

    private AuthResponse SignIn(AuthResult result)
    {
        SessionCookie.Append(Response, result.Token, result.ExpiresAt);

        return new AuthResponse(result.UserId, result.ExpiresAt);
    }
}
