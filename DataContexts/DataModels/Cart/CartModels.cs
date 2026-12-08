using System.ComponentModel.DataAnnotations;
using Eato.Api.DataContexts.DataModels.Common;
using Eato.Api.DataContexts.DataModels.Menu;
using Eato.Api.DataContexts.DataModels.Restaurant;
using RestaurantEntity = Eato.Api.DataContexts.DataModels.Restaurant.Restaurant;
using UserEntity = global::User;

namespace Eato.Api.DataContexts.DataModels.Cart;

public class Cart : IAuditableEntity
{
    [Key] public int CartId { get; set; }
    public Guid CartGuid { get; set; } = Guid.NewGuid();
    public int UserId { get; set; }
    public UserEntity User { get; set; } = null!;
    public int RestaurantId { get; set; }
    public RestaurantEntity Restaurant { get; set; } = null!;
    [Required, MaxLength(20)] public string Status { get; set; } = "open";
    public DateTimeOffset? CheckedOutAt { get; set; }
    public DateTimeOffset CreatedAt { get; set; } = DateTimeOffset.UtcNow;
    public int? CreatedBy { get; set; }
    public DateTimeOffset? UpdatedAt { get; set; }
    public int? UpdatedBy { get; set; }
    public ICollection<CartItem> Items { get; set; } = new List<CartItem>();
}

public class CartItem : IAuditableEntity
{
    [Key] public int CartItemId { get; set; }
    public Guid CartItemGuid { get; set; } = Guid.NewGuid();
    public int CartId { get; set; }
    public Cart Cart { get; set; } = null!;
    public int RestaurantId { get; set; }
    public int MenuItemId { get; set; }
    public MenuItem MenuItem { get; set; } = null!;
    public int? MenuItemVariantId { get; set; }
    public MenuItemVariant? MenuItemVariant { get; set; }
    public int Quantity { get; set; } = 1;
    public decimal UnitPriceAtAdd { get; set; }
    [MaxLength(500)] public string? SpecialInstructions { get; set; }
    public DateTimeOffset CreatedAt { get; set; } = DateTimeOffset.UtcNow;
    public int? CreatedBy { get; set; }
    public DateTimeOffset? UpdatedAt { get; set; }
    public int? UpdatedBy { get; set; }
    public ICollection<CartItemAddOn> AddOns { get; set; } = new List<CartItemAddOn>();
}

public class CartItemAddOn : IAuditableEntity
{
    [Key] public int CartItemAddOnId { get; set; }
    public Guid CartItemAddOnGuid { get; set; } = Guid.NewGuid();
    public int CartItemId { get; set; }
    public CartItem CartItem { get; set; } = null!;
    public int RestaurantId { get; set; }
    public int AddOnId { get; set; }
    public AddOn AddOn { get; set; } = null!;
    public int Quantity { get; set; } = 1;
    public decimal UnitPriceAtAdd { get; set; }
    public DateTimeOffset CreatedAt { get; set; } = DateTimeOffset.UtcNow;
    public int? CreatedBy { get; set; }
    public DateTimeOffset? UpdatedAt { get; set; }
    public int? UpdatedBy { get; set; }
}
