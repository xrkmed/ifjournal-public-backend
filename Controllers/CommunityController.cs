using IFJournal.API.Features.Community.CreateComment;
using IFJournal.API.Features.Community.CreatePost;
using IFJournal.API.Features.Community.GetCommunityPost;
using IFJournal.API.Features.Community.GetCommunityPostComment;
using IFJournal.API.Features.Community.GetFeed;
using IFJournal.API.Features.Community.GetTrendingTags;
using IFJournal.API.Features.Community.LikePost;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace IFJournal.API.Controllers;

[ApiController]
[Route("api/v1/community/posts")]
public class CommunityController(ISender mediator) : ControllerBase
{
    [HttpGet("trending")]
    public async Task<IActionResult> GetTrendingTags()
    {
        var result = await mediator.Send(new GetTrendingTagsQuery());
        return Ok(result);
    }

    [HttpPost]
    [Authorize(Policy = "Community.Create")]
    public async Task<IActionResult> Create([FromBody] CreatePostCommand command)
    {
        var result = await mediator.Send(command);
        return CreatedAtAction(nameof(Create), new { id = result.Id }, result);
    }

    [HttpGet]
    [Authorize(Policy = "Community.Read")]
    public async Task<IActionResult> GetFeed([FromQuery] GetCommunityFeedQuery query)
    {
        var result = await mediator.Send(query);
        return Ok(result);
    }

    [HttpPost("{id}/like")]
    [Authorize(Policy = "Community.Like")]
    public async Task<IActionResult> Like(Guid id)
    {
        var isLiked = await mediator.Send(new LikePostCommand(id));
        return Ok(new { IsLiked = isLiked });
    }

    [HttpPost("{postId}/comments")]
    [Authorize(Policy = "Community.Comment")]
    public async Task<IActionResult> CreateComment(Guid postId, [FromBody] CreateCommentCommand comment)
    {
        var result = await mediator.Send(new CreateCommentCommand(postId, comment.Content));
        return Ok(result);
    }

    [HttpGet("{postId}")]
    [Authorize(Policy = "Community.Read")]
    public async Task<IActionResult> GetPost(Guid postId)
    {
        var result = await mediator.Send(new GetCommunityPostQuery(postId));
        return Ok(result);
    }

    [HttpGet("{postId}/comments")]
    [Authorize(Policy = "Community.Comment")]
    public async Task<IActionResult> GetComments(Guid postId, [FromQuery] int skip = 0, [FromQuery] int take = 10)
    {
        var result = await mediator.Send(new GetCommunityPostCommentQuery(postId, skip, take));
        return Ok(result);
    }
}
