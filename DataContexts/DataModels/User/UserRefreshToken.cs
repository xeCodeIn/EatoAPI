using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

public class UserRefreshToken
{
    [Key]
    public int UserRefreshTokenId { get; set; }

    public Guid UserRefreshTokenGuid { get; set; } = Guid.NewGuid();

    [Required]
    public int UserId { get; set; }

    [ForeignKey(nameof(UserId))]
    public User User { get; set; } = null!;

    [Required]
    public string TokenHash { get; set; } = string.Empty;

    [Required]
    public Guid SessionId { get; set; } = Guid.NewGuid();

    public string? DeviceId { get; set; }

    public string? DeviceName { get; set; }

    public string? CreatedByIp { get; set; }

    public string? UserAgent { get; set; }

    [Required]
    public DateTimeOffset ExpiresAt { get; set; }

    public DateTimeOffset CreatedAt { get; set; } = DateTimeOffset.UtcNow;

    public DateTimeOffset? LastUsedAt { get; set; }

    public DateTimeOffset? RevokedAt { get; set; }

    public string? RevokedReason { get; set; }

    public Guid? ReplacedByTokenGuid { get; set; }
}
