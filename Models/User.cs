using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace IFJournal.API.Models;

public class User
{
    [Key]
    public Guid Id { get; set; }

    [EmailAddress]
    [MaxLength(200)]
    public required string Email { get; set; } // Validação estrita: @aluno.ifsc.edu.br

    [MaxLength(100)]
    public required string FullName { get; set; }

    // Identificador imutável fornecido pelo Google (sub claim)
    [MaxLength(255)]
    public string? GoogleSubjectId { get; set; }

    public bool IsActive { get; set; } = true;
    public bool IsPublic { get; set; } = true;
    public bool IsDeleted { get; set; } = false;

    public Guid? DeletedBy { get; set; }
    public DateTime? DeletedAt { get; set; }
    public bool IsSuspended { get; set; } = false;
    public Guid? SuspendedBy { get; set; }
    public DateTime? SuspendedAt { get; set; }

    [MaxLength(500)]
    public string? RefreshToken { get; set; }
    public DateTime? RefreshTokenExpiryTime { get; set; }

    // Auditoria
    public DateTime CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }

    // Relacionamentos
    public virtual UserProfile? Profile { get; set; }
    public virtual ICollection<UserRole> UserRoles { get; set; } = new List<UserRole>();

    // Controle de Convite
    public Guid? UsedInviteCodeId { get; set; }
    [ForeignKey("UsedInviteCodeId")]
    public virtual InviteCode? UsedInviteCode { get; set; }
}

public class Role
{
    [Key]
    public int Id { get; set; }

    [MaxLength(50)]
    public required string Name { get; set; } // "Admin", "Moderator", "Student"

    public virtual ICollection<UserRole> UserRoles { get; set; } = new List<UserRole>();
    public virtual ICollection<RolePermission> RolePermissions { get; set; } = new List<RolePermission>();
}

public class UserRole
{
    public Guid UserId { get; set; }
    public virtual User User { get; set; } = null!;

    public int RoleId { get; set; }
    public virtual Role Role { get; set; } = null!;
}

public class Permission
{
    [Key]
    public int Id { get; set; }

    [MaxLength(100)]
    public required string SystemName { get; set; } // Chave única para verificação em código (ex: "Events.Delete")

    [MaxLength(100)]
    public required string Module { get; set; } // Agrupador UI (ex: "Events", "Community")

    public string Description { get; set; } = string.Empty;

    public virtual ICollection<RolePermission> RolePermissions { get; set; } = new List<RolePermission>();
}

public class RolePermission
{
    public int RoleId { get; set; }
    public virtual Role Role { get; set; } = null!;

    public int PermissionId { get; set; }
    public virtual Permission Permission { get; set; } = null!;
}
