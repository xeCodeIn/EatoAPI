using System.ComponentModel.DataAnnotations;
using Eato.Api.DataContexts.DataModels.Common;
using Eato.Api.DataContexts.DataModels.Menu;
using Eato.Api.DataContexts.DataModels.Order;
using Eato.Api.DataContexts.DataModels.Restaurant;
using OrderEntity = Eato.Api.DataContexts.DataModels.Order.Order;
using RestaurantEntity = Eato.Api.DataContexts.DataModels.Restaurant.Restaurant;
using UserEntity = global::User;

namespace Eato.Api.DataContexts.DataModels.Promotion;

public class Coupon : IAuditableEntity
{
    [Key] public int CouponId { get; set; }
    public Guid CouponGuid { get; set; } = Guid.NewGuid();
    [Required, MaxLength(50)] public string Code { get; set; } = string.Empty;
    [Required, MaxLength(20)] public string DiscountType { get; set; } = "fixed";
    public decimal DiscountValue { get; set; }
    public decimal? MaximumDiscountAmount { get; set; }
    public decimal MinimumOrderAmount { get; set; }
    [Required, MaxLength(20)] public string FundedBy { get; set; } = "platform";
    public int? MaximumUses { get; set; }
    public int? MaximumUsesPerCustomer { get; set; }
    public int? RestaurantId { get; set; }
    public RestaurantEntity? Restaurant { get; set; }
    public DateTimeOffset StartsAt { get; set; }
    public DateTimeOffset? EndsAt { get; set; }
    public bool IsActive { get; set; } = true;
    public DateTimeOffset CreatedAt { get; set; } = DateTimeOffset.UtcNow;
    public int? CreatedBy { get; set; }
    public DateTimeOffset? UpdatedAt { get; set; }
    public int? UpdatedBy { get; set; }
}

public class CouponUsage : IAuditableEntity
{
    [Key] public int CouponUsageId { get; set; }
    public Guid CouponUsageGuid { get; set; } = Guid.NewGuid();
    public int CouponId { get; set; }
    public Coupon Coupon { get; set; } = null!;
    public int CustomerUserId { get; set; }
    public UserEntity Customer { get; set; } = null!;
    public int OrderId { get; set; }
    public OrderEntity Order { get; set; } = null!;
    public decimal DiscountAmount { get; set; }
    public DateTimeOffset UsedAt { get; set; } = DateTimeOffset.UtcNow;
    public DateTimeOffset CreatedAt { get; set; } = DateTimeOffset.UtcNow;
    public int? CreatedBy { get; set; }
    public DateTimeOffset? UpdatedAt { get; set; }
    public int? UpdatedBy { get; set; }
}

public class Promotion : IAuditableEntity
{
    [Key] public int PromotionId { get; set; }
    public Guid PromotionGuid { get; set; } = Guid.NewGuid();
    [Required, MaxLength(150)] public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    [Required, MaxLength(20)] public string DiscountType { get; set; } = "fixed";
    [Required, MaxLength(20)] public string FundedBy { get; set; } = "platform";
    public decimal DiscountValue { get; set; }
    public decimal? MaximumDiscountAmount { get; set; }
    public DateTimeOffset StartsAt { get; set; }
    public DateTimeOffset? EndsAt { get; set; }
    public bool IsActive { get; set; } = true;
    public DateTimeOffset CreatedAt { get; set; } = DateTimeOffset.UtcNow;
    public int? CreatedBy { get; set; }
    public DateTimeOffset? UpdatedAt { get; set; }
    public int? UpdatedBy { get; set; }
    public ICollection<PromotionItem> PromotionItems { get; set; } = new List<PromotionItem>();
}

public class PromotionItem : IAuditableEntity
{
    [Key] public int PromotionItemId { get; set; }
    public Guid PromotionItemGuid { get; set; } = Guid.NewGuid();
    public int PromotionId { get; set; }
    public Promotion Promotion { get; set; } = null!;
    public int? RestaurantId { get; set; }
    public RestaurantEntity? Restaurant { get; set; }
    public int? MenuItemId { get; set; }
    public MenuItem? MenuItem { get; set; }
    public DateTimeOffset CreatedAt { get; set; } = DateTimeOffset.UtcNow;
    public int? CreatedBy { get; set; }
    public DateTimeOffset? UpdatedAt { get; set; }
    public int? UpdatedBy { get; set; }
}
