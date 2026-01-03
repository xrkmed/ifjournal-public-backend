using IFJournal.API.Data;
using IFJournal.API.Models;
using IFJournal.API.Services;
using MediatR;

namespace IFJournal.API.Features.Community.CreateComment;

public class CreateCommentHandler(AppDbContext context, ICurrentUserService currentUserService) : IRequestHandler<CreateCommentCommand, CreateCommentResponse>
{
    public async Task<CreateCommentResponse> Handle(CreateCommentCommand request, CancellationToken cancellationToken)
    {
        var post = await context.CommunityPosts.FindAsync([request.PostId], cancellationToken);
        if (post == null) throw new KeyNotFoundException("Post não encontrado.");

        if (!post.CommentsEnabled) throw new InvalidOperationException("Comentários desativados para este post.");

        var comment = new CommunityComment
        {
            Id = Guid.NewGuid(),
            CommunityPostId = request.PostId,
            Content = request.Content,
            TimeCreation = DateTime.UtcNow,
            UserIdCreation = currentUserService.UserId,
            CommunityPost = post
            // Auditing auto-fills properties
        };

        context.CommunityComments.Add(comment);
        post.CommentCount++;

        await context.SaveChangesAsync(cancellationToken);

        return new CreateCommentResponse(comment.Id, comment.Content, comment.TimeCreation); // TimeCreation might be default until saved if not intercepted properly?
        // Actually, Interceptor runs BEFORE SaveChanges, so TimeCreation is set in context, but entity instance reflects it.
        // EF Core sets it on the entity instance.
    }
}
