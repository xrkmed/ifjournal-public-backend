using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace IFJournal.API.Models;

#region Institution
public class Institution
{
    public int Id { get; set; }
    public required string Name { get; set; } // "Instituto Federal de Santa Catarina"
    public required string Acronym { get; set; } // "IFSC"
    public virtual ICollection<Campus> Campuses { get; set; } = new List<Campus>();
}
public record SimpleInstitutionDto(int Id, string Name);

#endregion Institution

#region Campus
public class Campus
{
    public int Id { get; set; }
    public required string Name { get; set; } // Por enquanto, apenas o founder Sao José! 
    public int InstitutionId { get; set; }
    public virtual Institution Institution { get; set; } = null!;
    public virtual ICollection<Course> Courses { get; set; } = new List<Course>();
}
public record SimpleCampusDto(int Id, string Name, int InstitutionId);

#endregion Campus

#region Course
public class Course
{
    public int Id { get; set; }
    public required string Name { get; set; } // "Análise e Desenvolvimento de Sistemas"
    public int CampusId { get; set; } // Cursos são específicos de Campus
    public virtual Campus Campus { get; set; } = null!;
}
public record SimpleCourseDto(int Id, string Name, int CampusId);
#endregion Course



public class InviteCode
{
    [Key]
    public Guid Id { get; set; }

    [MaxLength(20)]
    public required string Code { get; set; } // Ex: "IFSC-2025-X9Y"

    public int MaxUses { get; set; }
    public int CurrentUses { get; set; }

    public DateTime? ExpirationDate { get; set; }

    public int AssociatedInstitutionId { get; set; } // Restringe convite à instituição

    public Guid CreatedByUserId { get; set; } // Quem gerou o convite (Admin/Moderador)

    [Timestamp]
    public byte[] Version { get; set; } = Array.Empty<byte>(); // Concorrência Otimista
}
