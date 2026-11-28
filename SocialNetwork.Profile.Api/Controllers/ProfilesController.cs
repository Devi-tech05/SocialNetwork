using Microsoft.AspNetCore.Mvc;
using SocialNetwork.Profile.Application.Abstractions.Services;
using SocialNetwork.Profile.Contracts.Responses;

namespace SocialNetwork.Profile.Api.Controllers;

[ApiController]
[Route("api/profiles")]
public class ProfilesController(IProfileService profileService) : ControllerBase
{
    [HttpGet("{userId:guid}")]
    public async Task<IActionResult> GetUserProfile(Guid userId, CancellationToken ct)
    {
        var response = await profileService.GetUserProfileAsync(userId, ct);

        return Ok(response);
    }
}
