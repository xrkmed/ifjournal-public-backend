using IFJournal.API.Features.Profile.GetProfile;
using IFJournal.API.Features.Profile.UpdatePrivacy;
using IFJournal.API.Features.Profile.UpdateProfile;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace IFJournal.API.Controllers;

[ApiController]
[Route("api/v1/profile")]
public class ProfileController(ISender mediator) : ControllerBase
{
    [HttpGet("{userId?}")]
    [Authorize]
    public async Task<IActionResult> GetProfile(Guid? userId)
    {
        var result = await mediator.Send(new GetProfileQuery(userId));
        return Ok(result);
    }

    [HttpPut]
    [Authorize]
    public async Task<IActionResult> UpdateProfile([FromBody] UpdateProfileCommand command)
    {
        var result = await mediator.Send(command);
        return Ok(result);
    }

    [HttpPut("privacy")]
    [Authorize]
    public async Task<IActionResult> UpdatePrivacy([FromBody] UpdatePrivacyCommand command)
    {
        var result = await mediator.Send(command);
        return Ok(result);
    }
}
