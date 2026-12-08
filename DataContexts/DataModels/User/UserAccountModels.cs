using System.ComponentModel.DataAnnotations;
using Eato.Api.DataContexts.DataModels.Common;

namespace Eato.Api.DataContexts.DataModels.User;

public class UserAddress : IAuditableEntity
{
    [Key] public int UserAddressId { get; set; }
    public Guid UserAddressGuid { get; set; } = Guid.NewGuid();
    public int UserId { get; set; }
    public global::User User { get; set; } = null!;
    [Required, MaxLength(80)] public string Label { get; set; } = string.Empty;
    [Required, MaxLength(150)] public string RecipientName { get; set; } = string.Empty;
    [MaxLength(30)] public string? PhoneNumber { get; set; }
    [Required, MaxLength(250)] public string AddressLine1 { get; set; } = string.Empty;
    [MaxLength(250)] public string? AddressLine2 { get; set; }
    [Required, MaxLength(100)] public string City { get; set; } = string.Empty;
    [MaxLength(100)] public string? StateOrProvince { get; set; }
    [MaxLength(20)] public string? PostalCode { get; set; }
    [Required, MaxLength(2)] public string CountryCode { get; set; } = string.Empty;
    public decimal? Latitude { get; set; }
    public decimal? Longitude { get; set; }
    [MaxLength(500)] public string? DeliveryInstructions { get; set; }
    public bool IsDefault { get; set; }
    public bool IsActive { get; set; } = true;
    public DateTimeOffset CreatedAt { get; set; } = DateTimeOffset.UtcNow;
    public int? CreatedBy { get; set; }
    public DateTimeOffset? UpdatedAt { get; set; }
    public int? UpdatedBy { get; set; }
}

public class UserSession
{
    [Key] public int UserSessionId { get; set; }
    public Guid UserSessionGuid { get; set; } = Guid.NewGuid();
    public int UserId { get; set; }
    public global::User User { get; set; } = null!;
    [MaxLength(100)] public string? DeviceId { get; set; }
    [MaxLength(150)] public string? DeviceName { get; set; }
    [MaxLength(64)] public string? CreatedFromIp { get; set; }
    [MaxLength(500)] public string? UserAgent { get; set; }
    public DateTimeOffset CreatedAt { get; set; } = DateTimeOffset.UtcNow;
    public DateTimeOffset ExpiresAt { get; set; }
    public DateTimeOffset? LastUsedAt { get; set; }
    public DateTimeOffset? RevokedAt { get; set; }
    [MaxLength(250)] public string? RevokedReason { get; set; }
}
