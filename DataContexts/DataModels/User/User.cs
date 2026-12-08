using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Eato.Api.DataContexts.DataModels.Common;
using Eato.Api.DataContexts.DataModels.Delivery;
using Eato.Api.DataContexts.DataModels.Restaurant;
using Eato.Api.DataContexts.DataModels.User;

public class User
{
    [Key]
    public int UserId { get; set; }
    public Guid UserGuid { get; set; } = Guid.NewGuid();
    public string? Name { get; set; }
    public string? UserName { get; set; }
    public string? Gender { get; set; }
    public DateOnly? DateOfBirth { get; set; }
    public string? MobileNumber { get; set; }
    public required string EmailId { get; set; }
    public string PasswordHash { get; set; } = string.Empty;
    public int StatusId { get; set; }
    [ForeignKey(nameof(StatusId))]
    public Status Status { get; set; } = null!;
    public DateTimeOffset AddedOn { get; set; } = DateTimeOffset.UtcNow;
    public ICollection<UserRefreshToken> RefreshTokens { get; set; } = new List<UserRefreshToken>();
    public ICollection<UserRole> UserRoles { get; set; } = new List<UserRole>();
    public ICollection<UserAddress> Addresses { get; set; } = new List<UserAddress>();
    public ICollection<UserSession> Sessions { get; set; } = new List<UserSession>();
    public ICollection<Restaurant> Restaurants { get; set; } = new List<Restaurant>();
    public DeliveryPartner? DeliveryPartner { get; set; }
    public int? SubscriptionId { get; set; }
    [ForeignKey(nameof(SubscriptionId))]
    public UserSubscription? Subscription { get; set; }
}