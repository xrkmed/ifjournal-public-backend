using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace IFJournal.API.Models;

public class Event : IAuditableEntity
{
    public Guid Id { get; set; }

    [MaxLength(200)]
    public required string Title { get; set; }

    public string Description { get; set; } = string.Empty;

    public DateTime StartTime { get; set; }
    public DateTime EndTime { get; set; }

    public string Location { get; set; } = string.Empty;
    public string? ImageUrl { get; set; }

    // Instituicao
    public int? CampusId { get; set; }
    [ForeignKey("CampusId")]
    public Campus? Campus { get; set; }

    // Auditoria
    public DateTime TimeCreation { get; set; }
    public Guid? UserIdCreation { get; set; }
    [ForeignKey("UserIdCreation")]
    public User? UserCreation { get; set; }
    public DateTime? TimeModification { get; set; }
    public Guid? UserIdModification { get; set; }
    [ForeignKey("UserIdModification")]
    public User? UserModification { get; set; }

    public bool IsDeleted { get; set; }
    public DateTime? DeletedAt { get; set; }
    public Guid? DeletedBy { get; set; }

    public virtual ICollection<EventSubscription> Subscriptions { get; set; } = new List<EventSubscription>();
}

public class EventSubscription
{
    public Guid EventId { get; set; }
    public Guid UserId { get; set; }
    public DateTime SubscribedAt { get; set; }
}
