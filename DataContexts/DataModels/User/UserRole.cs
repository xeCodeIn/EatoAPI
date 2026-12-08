

using System.ComponentModel.DataAnnotations;

namespace Eato.Api.DataContexts.DataModels.User;

public class Role
{
    [Key] public int RoleId { get; set; }
    public Guid RoleGuid { get; set; } = Guid.NewGuid();
    [Required, MaxLength(80)] public string RoleName { get; set; } = string.Empty;
    public ICollection<UserRole> UserRoles { get; set; } = new List<UserRole>();
    public ICollection<RolePermission> RolePermissions { get; set; } = new List<RolePermission>();
}

public class UserRole
{
    [Key] public int UserRoleId { get; set; }
    public Guid UserRoleGuid { get; set; } = Guid.NewGuid();
    public int UserId { get; set; }
    public global::User User { get; set; } = null!;
    public int RoleId { get; set; }
    public Role Role { get; set; } = null!;
    public DateTimeOffset AssignedAt { get; set; } = DateTimeOffset.UtcNow;
}

public class Permission
{
    [Key] public int PermissionId { get; set; }
    public Guid PermissionGuid { get; set; } = Guid.NewGuid();
    [Required, MaxLength(100)] public string Code { get; set; } = string.Empty;
    [MaxLength(250)] public string? Description { get; set; }
    public ICollection<RolePermission> RolePermissions { get; set; } = new List<RolePermission>();
}

public class RolePermission
{
    [Key] public int RolePermissionId { get; set; }
    public Guid RolePermissionGuid { get; set; } = Guid.NewGuid();
    public int RoleId { get; set; }
    public Role Role { get; set; } = null!;
    public int PermissionId { get; set; }
    public Permission Permission { get; set; } = null!;
}

