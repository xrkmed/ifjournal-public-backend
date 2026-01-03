using IFJournal.API.Data;
using IFJournal.API.Infrastructure.Services;
using IFJournal.API.Models;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace IFJournal.API.Features.Community.CreatePost;

public class CreatePostHandler(
    AppDbContext context) : IRequestHandler<CreatePostCommand, CreatePostResponse>
{
    public async Task<CreatePostResponse> Handle(CreatePostCommand request, CancellationToken cancellationToken)
    {
        var post = new CommunityPost
        {
            Id = Guid.NewGuid(),
            Content = request.Content,
            ImageUrl = request.ImageUrl,
            IsAnonymous = request.IsAnonymous,
            CommentsEnabled = request.CommentsEnabled,
            // Tags logic below
        };

        // Handle Tags (Get or Create)
        foreach (var tagName in request.Tags)
        {
            var tag = await context.PostTags
                .FirstOrDefaultAsync(t => t.Name == tagName, cancellationToken);

            if (tag == null)
            {
                tag = new PostTag { Name = tagName };
                context.PostTags.Add(tag);
            }

            post.Tags.Add(tag);
        }

        context.CommunityPosts.Add(post);
        await context.SaveChangesAsync(cancellationToken);

        return new CreatePostResponse(post.Id);
    }
}
