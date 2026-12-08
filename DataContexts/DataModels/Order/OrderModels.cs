using System.ComponentModel.DataAnnotations;
using Eato.Api.DataContexts.DataModels.Common;
using Eato.Api.DataContexts.DataModels.Delivery;
using Eato.Api.DataContexts.DataModels.Menu;
using Eato.Api.DataContexts.DataModels.Restaurant;
using RestaurantEntity = Eato.Api.DataContexts.DataModels.Restaurant.Restaurant;
using UserEntity = global::User;

namespace Eato.Api.DataContexts.DataModels.Order;

public class Order : IAuditableEntity
{
    [Key] public int OrderId { get; set; }
    public Guid OrderGuid { get; set; } = Guid.NewGuid();
    [Required, MaxLength(50)] public string OrderNumber { get; set; } = string.Empty;
    public int CustomerUserId { get; set; }
    public UserEntity Customer { get; set; } = null!;
    public int RestaurantId { get; set; }
    public RestaurantEntity Restaurant { get; set; } = null!;
    [Required, MaxLength(30)] public string Status { get; set; } = "pending";
    [Required, MaxLength(30)] public string PaymentStatus { get; set; } = "pending";
    [Required, MaxLength(3)] public string CurrencyCode { get; set; } = "USD";
    public decimal Subtotal { get; set; }
    public decimal TaxTotal { get; set; }
    public decimal DeliveryFee { get; set; }
    public decimal PackagingCharge { get; set; }
    public decimal PlatformFee { get; set; }
    public decimal ServiceFee { get; set; }
    public decimal DiscountTotal { get; set; }
    public decimal Total { get; set; }
    [Required, MaxLength(150)] public string RestaurantNameSnapshot { get; set; } = string.Empty;
    [Required, MaxLength(1000)] public string PickupAddress { get; set; } = string.Empty;
    public decimal? PickupLatitude { get; set; }
    public decimal? PickupLongitude { get; set; }
    [Required, MaxLength(1000)] public string DeliveryAddress { get; set; } = string.Empty;
    [MaxLength(30)] public string? DeliveryPhoneNumber { get; set; }
    public decimal? DeliveryLatitude { get; set; }
    public decimal? DeliveryLongitude { get; set; }
    [MaxLength(500)] public string? DeliveryInstructions { get; set; }
    public DateTimeOffset PlacedAt { get; set; } = DateTimeOffset.UtcNow;
    public DateTimeOffset? CompletedAt { get; set; }
    public DateTimeOffset CreatedAt { get; set; } = DateTimeOffset.UtcNow;
    public int? CreatedBy { get; set; }
    public DateTimeOffset? UpdatedAt { get; set; }
    public int? UpdatedBy { get; set; }
    public ICollection<OrderItem> Items { get; set; } = new List<OrderItem>();
    public ICollection<OrderStatusHistory> StatusHistory { get; set; } = new List<OrderStatusHistory>();
    public ICollection<DeliveryAssignment> DeliveryAssignments { get; set; } = new List<DeliveryAssignment>();
}

public class OrderItem : IAuditableEntity
{
    [Key] public int OrderItemId { get; set; }
    public Guid OrderItemGuid { get; set; } = Guid.NewGuid();
    public int OrderId { get; set; }
    public Order Order { get; set; } = null!;
    public int RestaurantId { get; set; }
    public int? MenuItemId { get; set; }
    public MenuItem? MenuItem { get; set; }
    public int? MenuItemVariantId { get; set; }
    public MenuItemVariant? MenuItemVariant { get; set; }
    [Required, MaxLength(180)] public string ItemNameSnapshot { get; set; } = string.Empty;
    [MaxLength(120)] public string? VariantNameSnapshot { get; set; }
    [Required, MaxLength(24)] public string FoodTypeSnapshot { get; set; } = "unspecified";
    public decimal UnitPrice { get; set; }
    public int Quantity { get; set; }
    public decimal LineTotal { get; set; }
    [MaxLength(500)] public string? SpecialInstructions { get; set; }
    public DateTimeOffset CreatedAt { get; set; } = DateTimeOffset.UtcNow;
    public int? CreatedBy { get; set; }
    public DateTimeOffset? UpdatedAt { get; set; }
    public int? UpdatedBy { get; set; }
    public ICollection<OrderItemAddOn> AddOns { get; set; } = new List<OrderItemAddOn>();
}

public class OrderItemAddOn : IAuditableEntity
{
    [Key] public int OrderItemAddOnId { get; set; }
    public Guid OrderItemAddOnGuid { get; set; } = Guid.NewGuid();
    public int OrderItemId { get; set; }
    public OrderItem OrderItem { get; set; } = null!;
    public int RestaurantId { get; set; }
    public int? AddOnId { get; set; }
    public AddOn? AddOn { get; set; }
    [Required, MaxLength(120)] public string AddOnNameSnapshot { get; set; } = string.Empty;
    public decimal UnitPrice { get; set; }
    public int Quantity { get; set; }
    public DateTimeOffset CreatedAt { get; set; } = DateTimeOffset.UtcNow;
    public int? CreatedBy { get; set; }
    public DateTimeOffset? UpdatedAt { get; set; }
    public int? UpdatedBy { get; set; }
}

public class OrderStatusHistory : IAuditableEntity
{
    [Key] public int OrderStatusHistoryId { get; set; }
    public Guid OrderStatusHistoryGuid { get; set; } = Guid.NewGuid();
    public int OrderId { get; set; }
    public Order Order { get; set; } = null!;
    [MaxLength(30)] public string? PreviousStatus { get; set; }
    [Required, MaxLength(30)] public string NewStatus { get; set; } = string.Empty;
    public DateTimeOffset ChangedAt { get; set; } = DateTimeOffset.UtcNow;
    [MaxLength(500)] public string? Note { get; set; }
    public DateTimeOffset CreatedAt { get; set; } = DateTimeOffset.UtcNow;
    public int? CreatedBy { get; set; }
    public DateTimeOffset? UpdatedAt { get; set; }
    public int? UpdatedBy { get; set; }
}

public class OrderNote : IAuditableEntity
{
    [Key] public int OrderNoteId { get; set; }
    public Guid OrderNoteGuid { get; set; } = Guid.NewGuid();
    public int OrderId { get; set; }
    public Order Order { get; set; } = null!;
    [Required] public string Note { get; set; } = string.Empty;
    public bool IsInternal { get; set; }
    public DateTimeOffset CreatedAt { get; set; } = DateTimeOffset.UtcNow;
    public int? CreatedBy { get; set; }
    public DateTimeOffset? UpdatedAt { get; set; }
    public int? UpdatedBy { get; set; }
}

public class OrderCancellation : IAuditableEntity
{
    [Key] public int OrderCancellationId { get; set; }
    public Guid OrderCancellationGuid { get; set; } = Guid.NewGuid();
    public int OrderId { get; set; }
    public Order Order { get; set; } = null!;
    public int? RequestedByUserId { get; set; }
    public UserEntity? RequestedByUser { get; set; }
    [Required, MaxLength(500)] public string Reason { get; set; } = string.Empty;
    [Required, MaxLength(30)] public string Status { get; set; } = "requested";
    public decimal? RefundAmount { get; set; }
    public DateTimeOffset CancelledAt { get; set; } = DateTimeOffset.UtcNow;
    public DateTimeOffset CreatedAt { get; set; } = DateTimeOffset.UtcNow;
    public int? CreatedBy { get; set; }
    public DateTimeOffset? UpdatedAt { get; set; }
    public int? UpdatedBy { get; set; }
}
