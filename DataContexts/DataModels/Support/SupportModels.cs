using System.ComponentModel.DataAnnotations;
using Eato.Api.DataContexts.DataModels.Common;
using UserEntity = global::User;

namespace Eato.Api.DataContexts.DataModels.Support;

public class SupportTicket : IAuditableEntity
{
    [Key] public int SupportTicketId { get; set; }
    public Guid SupportTicketGuid { get; set; } = Guid.NewGuid();
    [Required, MaxLength(50)] public string TicketNumber { get; set; } = string.Empty;
    public int UserId { get; set; }
    public UserEntity User { get; set; } = null!;
    [Required, MaxLength(200)] public string Subject { get; set; } = string.Empty;
    [MaxLength(50)] public string? Category { get; set; }
    [Required, MaxLength(20)] public string Status { get; set; } = "open";
    [Required, MaxLength(20)] public string Priority { get; set; } = "normal";
    public DateTimeOffset? ClosedAt { get; set; }
    public DateTimeOffset CreatedAt { get; set; } = DateTimeOffset.UtcNow;
    public int? CreatedBy { get; set; }
    public DateTimeOffset? UpdatedAt { get; set; }
    public int? UpdatedBy { get; set; }
    public ICollection<SupportMessage> Messages { get; set; } = new List<SupportMessage>();
}

public class SupportMessage
{
    [Key] public int SupportMessageId { get; set; }
    public Guid SupportMessageGuid { get; set; } = Guid.NewGuid();
    public int SupportTicketId { get; set; }
    public SupportTicket SupportTicket { get; set; } = null!;
    public int SenderUserId { get; set; }
    public UserEntity Sender { get; set; } = null!;
    [Required] public string Message { get; set; } = string.Empty;
    public bool IsInternal { get; set; }
    public DateTimeOffset CreatedAt { get; set; } = DateTimeOffset.UtcNow;
}
