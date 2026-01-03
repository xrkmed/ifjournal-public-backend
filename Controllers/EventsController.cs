using IFJournal.API.Features.Events.CreateEvent;
using IFJournal.API.Features.Events.EditEvent;
using IFJournal.API.Features.Events.DeleteEvent;
using IFJournal.API.Features.Events.GetEventById;
using IFJournal.API.Features.Events.GetEvents;
using IFJournal.API.Features.Events.SubscribeEvent;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace IFJournal.API.Controllers;

[ApiController]
[Route("api/v1/events")]
public class EventsController(ISender mediator) : ControllerBase
{
    [HttpPost]
    [Authorize(Policy = "Events.Create")]
    public async Task<IActionResult> Create([FromBody] CreateEventCommand command)
    {
        var result = await mediator.Send(command);
        return CreatedAtAction(nameof(Create), new { id = result.Id }, result);
    }

    [HttpPatch("{id}")]
    [Authorize(Policy = "Events.Create")]
    public async Task<IActionResult> Edit(Guid id, [FromBody] EditEventCommand command)
    {
         var result = await mediator.Send(command with { Id = id });
         return Ok(result);
    }

    [HttpGet]
    [Authorize(Policy = "Events.Read")]
    public async Task<IActionResult> Get([FromQuery] GetEventsQuery query)
    {
        var result = await mediator.Send(query);
        return Ok(result);
    }

    [HttpGet("{id}")]
    [Authorize(Policy = "Events.Read")]
    public async Task<IActionResult> GetById(Guid id)
    {
        var result = await mediator.Send(new GetEventByIdQuery(id));
        return Ok(result);
    }

    [HttpPost("{id}/subscribe")]
    [Authorize(Policy = "Events.Subscribe")]
    public async Task<IActionResult> Subscribe(Guid id)
    {
        var isSubscribed = await mediator.Send(new SubscribeEventCommand(id));
        return Ok(new { IsSubscribed = isSubscribed });
    }

    [HttpDelete("{id}")]
    [Authorize(Policy = "Events.Admin")]
    public async Task<IActionResult> Delete(Guid id)
    {
        var result = await mediator.Send(new DeleteEventCommand(id));
        return Ok(result);
    }
}
