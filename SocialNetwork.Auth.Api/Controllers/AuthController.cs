using Microsoft.AspNetCore.Mvc;
using SocialNetwork.Auth.Contracts.Requests;
using SocialNetwork.Auth.Contracts.Responses;
using SocialNetwork.Auth.Services.Interfaces;

namespace SocialNetwork.Auth.Api.Controllers;

[ApiController]
[Route("api/auth")]
public class AuthController(IRegistrationService registrationService) : ControllerBase
{
    [HttpPost("register")]
    public async Task<IActionResult> Register(RegisterRequest request, CancellationToken ct)
    {
        var response = await registrationService.RegisterAsync(request, ct);

        return StatusCode(StatusCodes.Status201Created, response);
    }
}
