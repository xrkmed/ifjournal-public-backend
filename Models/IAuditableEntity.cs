namespace IFJournal.API.Models;

public interface IAuditableEntity
{
    DateTime TimeCreation { get; set; }
    Guid? UserIdCreation { get; set; }
    DateTime? TimeModification { get; set; }
    Guid? UserIdModification { get; set; }
}
