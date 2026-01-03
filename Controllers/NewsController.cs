using IFJournal.API.Features.News.CreateNews;
using IFJournal.API.Features.News.CreateNewsComment;
using IFJournal.API.Features.News.GetCategories;
using IFJournal.API.Features.News.GetNews;
using IFJournal.API.Features.News.GetNewsComment;
using IFJournal.API.Features.News.GetNewsFeed;
using IFJournal.API.Features.News.LikeNews;
using IFJournal.API.Features.News.EditNews;
using IFJournal.API.Features.News.DeleteNews;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace IFJournal.API.Controllers;

[ApiController]
[Route("api/v1/news")]
public class NewsController(ISender mediator) : ControllerBase
{
    [HttpGet("categories")]
    public async Task<IActionResult> GetCategories()
    {
        var result = await mediator.Send(new GetCategoriesQuery());
        return Ok(result);
    }

    [HttpPost]
    [Authorize(Policy = "News.Create")]
    public async Task<IActionResult> Create([FromBody] CreateNewsCommand command)
    {
        var result = await mediator.Send(command);
        return CreatedAtAction(nameof(Create), new { id = result.Id }, result);
    }

    [HttpPatch("{id}")]
    [Authorize(Policy = "News.Create")]
    public async Task<IActionResult> Edit(Guid id, [FromBody] EditNewsCommand command)
    {
        var result = await mediator.Send(command with { Id = id });
        return Ok(result);
    }

    [HttpDelete("{id}")]
    [Authorize(Policy = "News.Create")]
    public async Task<IActionResult> Delete(Guid id)
    {
        await mediator.Send(new DeleteNewsCommand(id));
        return NoContent();
    }

    [HttpGet]
    [Authorize(Policy = "News.Read")]
    public async Task<IActionResult> GetFeed([FromQuery] GetNewsFeedQuery query)
    {
        var result = await mediator.Send(query);
        return Ok(result);
    }

    [HttpPost("{id}/like")]
    [Authorize(Policy = "News.Like")]
    public async Task<IActionResult> Like(Guid id)
    {
        var isLiked = await mediator.Send(new LikeNewsCommand(id));
        return Ok(new { IsLiked = isLiked });
    }

    [HttpGet("{id}")]
    [Authorize(Policy = "News.Read")]
    public async Task<IActionResult> GetNews(Guid id)
    {
        var result = await mediator.Send(new GetNewsQuery(id));
        return Ok(result);
    }

    [HttpGet("{id}/comments")]
    [Authorize(Policy = "News.Read")]
    public async Task<IActionResult> GetNewsComments(Guid id, [FromQuery] int skip, [FromQuery] int take)
    {
        var result = await mediator.Send(new GetNewsCommentQuery(id, skip, take));
        return Ok(result);
    }

    [HttpPost("{id}/comment")]
    [Authorize(Policy = "News.Comment")]
    public async Task<IActionResult> Comment(Guid id, [FromBody] CreateNewsCommentBodyFormat request)
    {
        var result = await mediator.Send(new CreateNewsCommentCommand(request.Content, id));
        return Ok(result);
    }
}
