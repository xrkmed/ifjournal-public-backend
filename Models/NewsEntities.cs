using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace IFJournal.API.Models;

public class NewsArea
{
    public int Id { get; set; }
    public required string Name { get; set; } // Ex: "Estágio", "Aviso"
    public string ColorHex { get; set; } = "#000000"; // Para renderização visual no aplicativo (badges)
}

public class NewsArticle : IAuditableEntity
{
    public Guid Id { get; set; }

    [MaxLength(200)]
    public required string Title { get; set; }

    public required string Content { get; set; } // Content será recebido em Markdown

    public int ViewCount { get; set; }

    // Categorização
    public int NewsAreaId { get; set; }
    public virtual NewsArea NewsArea { get; set; } = null!;

    // Campus associado
    public int? CampusId { get; set; }
    public virtual Campus? Campus { get; set; } = null!;

    // Se for globalizado
    public bool IsGlobal { get; set; } = false;

    // Auditoria
    public DateTime TimeCreation { get; set; }
    public Guid? UserIdCreation { get; set; }
    [ForeignKey("UserIdCreation")]
    public User? UserCreation { get; set; }
    public DateTime? TimeModification { get; set; }
    public Guid? UserIdModification { get; set; }
    [ForeignKey("UserIdModification")]
    public User? UserModification { get; set; }

    public bool IsDeleted { get; set; } = false;
    public DateTime? TimeDeletion { get; set; }
    public Guid? UserIdDeletion { get; set; }
    [ForeignKey("UserIdDeletion")]
    public User? UserDeletion { get; set; }

    // Interações
    public virtual ICollection<NewsLike> Likes { get; set; } = new List<NewsLike>();
    public virtual ICollection<NewsComment> Comments { get; set; } = new List<NewsComment>();
}

public class NewsLike
{
    public Guid NewsArticleId { get; set; }
    public Guid UserId { get; set; } // Quem curtiu
}

public class NewsComment : IAuditableEntity
{
    public Guid Id { get; set; }
    public Guid NewsArticleId { get; set; }
    public required string Content { get; set; } // Aqui content será uma string normal.

    public DateTime TimeCreation { get; set; }
    public Guid? UserIdCreation { get; set; } // Autor
    [ForeignKey("UserIdCreation")]
    public User? UserCreation { get; set; }
    public DateTime? TimeModification { get; set; }
    public Guid? UserIdModification { get; set; }
    [ForeignKey("UserIdModification")]
    public User? UserModification { get; set; }
}
