using System.ComponentModel.DataAnnotations;
using Eato.Api.DataContexts.DataModels.Common;
using UserEntity = global::User;

namespace Eato.Api.DataContexts.DataModels.Notification;

public class NotificationTemplate : IAuditableEntity
{
    [Key] public int NotificationTemplateId { get; set; }
    public Guid NotificationTemplateGuid { get; set; } = Guid.NewGuid();
    [Required, MaxLength(80)] public string Code { get; set; } = string.Empty;
    [Required, MaxLength(120)] public string Name { get; set; } = string.Empty;
    [Required, MaxLength(30)] public string Type { get; set; } = string.Empty;
    [MaxLength(200)] public string? SubjectTemplate { get; set; }
    [Required] public string BodyTemplate { get; set; } = string.Empty;
    public bool IsActive { get; set; } = true;
    public DateTimeOffset CreatedAt { get; set; } = DateTimeOffset.UtcNow;
    public int? CreatedBy { get; set; }
    public DateTimeOffset? UpdatedAt { get; set; }
    public int? UpdatedBy { get; set; }
}

public class Notification : IAuditableEntity
{
    [Key] public int NotificationId { get; set; }
    public Guid NotificationGuid { get; set; } = Guid.NewGuid();
    public int UserId { get; set; }
    public UserEntity User { get; set; } = null!;
    public int? NotificationTemplateId { get; set; }
    public NotificationTemplate? NotificationTemplate { get; set; }
    [Required, MaxLength(30)] public string Type { get; set; } = string.Empty;
    [Required, MaxLength(200)] public string Title { get; set; } = string.Empty;
    [Required] public string Message { get; set; } = string.Empty;
    public bool IsRead { get; set; }
    public DateTimeOffset? ReadAt { get; set; }
    public DateTimeOffset CreatedAt { get; set; } = DateTimeOffset.UtcNow;
    public int? CreatedBy { get; set; }
    public DateTimeOffset? UpdatedAt { get; set; }
    public int? UpdatedBy { get; set; }
}
