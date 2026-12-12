using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SocialNetwork.Auth.Contracts.Authentication;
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

        return Ok(ToResponse(result));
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

        return Ok(ToResponse(result));
    }

    [HttpPost("refresh")]
    public async Task<IActionResult> Refresh(RefreshRequest request, CancellationToken ct)
    {
        var result = await authService.RefreshAsync(request, ct);

        return Ok(ToResponse(result));
    }

    [HttpPost("logout")]
    public async Task<IActionResult> Logout(LogoutRequest request, CancellationToken ct)
    {
        await authService.LogoutAsync(request.RefreshToken, ct);

        return NoContent();
    }

    [Authorize]
    [HttpGet("me")]
    public async Task<IActionResult> Me(CancellationToken ct)
    {
        var userId = Guid.Parse(User.FindFirstValue(AuthClaimNames.Subject)!);
        var response = await authService.GetMeAsync(userId, ct);

        return Ok(response);
    }

    private static AuthResponse ToResponse(AuthResult result) =>
        new(result.UserId, result.AccessToken, result.AccessTokenExpiresAt, result.RefreshToken);
}
