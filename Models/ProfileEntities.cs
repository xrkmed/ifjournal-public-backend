using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace IFJournal.API.Models;

public class UserProfile
{
    [Key, ForeignKey("User")]
    public Guid UserId { get; set; }
    public virtual User User { get; set; } = null!;

    public string? PhotoUrl { get; set; } // URL pública (Blob Storage)

    [MaxLength(500)]
    public string? Bio { get; set; } // "Descrição do perfil"

    // Vínculos Institucionais
    public int InstitutionId { get; set; }
    public virtual Institution Institution { get; set; } = null!;

    public int CampusId { get; set; }
    public virtual Campus Campus { get; set; } = null!;

    public int CourseId { get; set; }
    public virtual Course Course { get; set; } = null!;

    // Preferências
    public virtual ICollection<UserInterest> Interests { get; set; } = new List<UserInterest>();
}

public class UserInterest
{
    public Guid UserProfileId { get; set; }
    public virtual UserProfile UserProfile { get; set; } = null!;

    public int InterestAreaId { get; set; }
    public virtual NewsArea InterestArea { get; set; } = null!;
}
