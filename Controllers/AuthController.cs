using IFJournal.API.Features.Auth.CompleteRegistration;
using IFJournal.API.Features.Auth.LoginGoogle;
using IFJournal.API.Features.Auth.RefreshToken;
using IFJournal.API.Features.Auth.VerifyInvite;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace IFJournal.API.Controllers;

[ApiController]
[Route("api/v1/auth")]
public class AuthController(ISender mediator) : ControllerBase
{
    [HttpPost("google-login")]
    [AllowAnonymous]
    public async Task<IActionResult> Login([FromBody] LoginGoogleCommand command)
    {
        var result = await mediator.Send(command);
        return Ok(result);
    }

    [HttpPost("complete-registration")]
    [AllowAnonymous]
    public async Task<IActionResult> CompleteRegistration([FromBody] CompleteRegistrationCommand command)
    {
        var result = await mediator.Send(command);
        return Ok(result);
    }

    [HttpPost("refresh-token")]
    public async Task<IActionResult> Refresh([FromBody] RefreshTokenCommand command)
    {
        var result = await mediator.Send(command);
        return Ok(result);
    }

    [HttpPost("invite/verify")]
    [AllowAnonymous]
    public async Task<IActionResult> VerifyInvite([FromBody] VerifyInviteCommand command)
    {
        var result = await mediator.Send(command);
        return Ok(result);
    }
}
