using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace IFJournal.API.Models;

public class CommunityPost : IAuditableEntity
{
    public Guid Id { get; set; }

    [MaxLength(256)]
    public required string Content { get; set; }

    public string? ImageUrl { get; set; }

    public bool IsAnonymous { get; set; }
    public bool CommentsEnabled { get; set; }

    public int LikeCount { get; set; }
    public int CommentCount { get; set; }

    // Auditoria 
    public DateTime TimeCreation { get; set; }
    public Guid? UserIdCreation { get; set; }
    public DateTime? TimeModification { get; set; }
    public Guid? UserIdModification { get; set; }

    public virtual ICollection<PostTag> Tags { get; set; } = new List<PostTag>();
    public virtual ICollection<PostLike> Likes { get; set; } = new List<PostLike>();
    public virtual ICollection<CommunityComment> Comments { get; set; } = new List<CommunityComment>();
    public virtual User User { get; set; } = null!;
}

public class PostTag
{
    public int Id { get; set; }
    public required string Name { get; set; } // "TCC", "Dúvida"
    public virtual ICollection<CommunityPost> Posts { get; set; } = new List<CommunityPost>();
}

public class PostLike
{
    public Guid CommunityPostId { get; set; }
    public Guid UserId { get; set; }
    public DateTime TimeCreation { get; set; }
}

public class CommunityComment : IAuditableEntity
{
    public Guid Id { get; set; }
    public Guid CommunityPostId { get; set; }
    [ForeignKey("CommunityPostId")]
    public CommunityPost CommunityPost { get; set; } = null!;
    public required string Content { get; set; }

    public DateTime TimeCreation { get; set; }
    public Guid? UserIdCreation { get; set; }
    public DateTime? TimeModification { get; set; }
    public Guid? UserIdModification { get; set; }

    // User relationship explicitly via UserIdCreation:
    [ForeignKey("UserIdCreation")]
    public virtual User UserCreation { get; set; } = null!;
}
