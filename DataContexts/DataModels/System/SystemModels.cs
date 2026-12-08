using System.ComponentModel.DataAnnotations;
using Eato.Api.DataContexts.DataModels.Common;
using UserEntity = global::User;

namespace Eato.Api.DataContexts.DataModels.SystemManagement;

public class AuditLog
{
    [Key] public int AuditLogId { get; set; }
    public Guid AuditLogGuid { get; set; } = Guid.NewGuid();
    public int? ActorUserId { get; set; }
    public UserEntity? ActorUser { get; set; }
    [Required, MaxLength(100)] public string Action { get; set; } = string.Empty;
    [Required, MaxLength(150)] public string EntityName { get; set; } = string.Empty;
    [MaxLength(100)] public string? EntityKey { get; set; }
    public string? OldValues { get; set; }
    public string? NewValues { get; set; }
    [MaxLength(64)] public string? IpAddress { get; set; }
    public DateTimeOffset OccurredAt { get; set; } = DateTimeOffset.UtcNow;
}

public class ApplicationSetting : IAuditableEntity
{
    [Key] public int ApplicationSettingId { get; set; }
    public Guid ApplicationSettingGuid { get; set; } = Guid.NewGuid();
    [Required, MaxLength(120)] public string SettingKey { get; set; } = string.Empty;
    public string? SettingValue { get; set; }
    [MaxLength(500)] public string? Description { get; set; }
    public bool IsActive { get; set; } = true;
    public DateTimeOffset CreatedAt { get; set; } = DateTimeOffset.UtcNow;
    public int? CreatedBy { get; set; }
    public DateTimeOffset? UpdatedAt { get; set; }
    public int? UpdatedBy { get; set; }
}

public class FileAttachment
{
    [Key] public int FileAttachmentId { get; set; }
    public Guid FileAttachmentGuid { get; set; } = Guid.NewGuid();
    public int? UploadedByUserId { get; set; }
    public UserEntity? UploadedByUser { get; set; }
    [Required, MaxLength(255)] public string FileName { get; set; } = string.Empty;
    [Required, MaxLength(500)] public string StoragePath { get; set; } = string.Empty;
    [Required, MaxLength(150)] public string ContentType { get; set; } = string.Empty;
    public long SizeBytes { get; set; }
    [MaxLength(128)] public string? Checksum { get; set; }
    public DateTimeOffset CreatedAt { get; set; } = DateTimeOffset.UtcNow;
}
