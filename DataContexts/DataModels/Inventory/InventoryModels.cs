using System.ComponentModel.DataAnnotations;
using Eato.Api.DataContexts.DataModels.Common;
using Eato.Api.DataContexts.DataModels.Menu;
using Eato.Api.DataContexts.DataModels.Restaurant;
using RestaurantEntity = Eato.Api.DataContexts.DataModels.Restaurant.Restaurant;

namespace Eato.Api.DataContexts.DataModels.Inventory;

public class Ingredient : IAuditableEntity
{
    [Key] public int IngredientId { get; set; }
    public Guid IngredientGuid { get; set; } = Guid.NewGuid();
    [Required, MaxLength(150)] public string Name { get; set; } = string.Empty;
    [MaxLength(60)] public string? SKU { get; set; }
    [Required, MaxLength(30)] public string UnitOfMeasure { get; set; } = string.Empty;
    public bool IsActive { get; set; } = true;
    public DateTimeOffset CreatedAt { get; set; } = DateTimeOffset.UtcNow;
    public int? CreatedBy { get; set; }
    public DateTimeOffset? UpdatedAt { get; set; }
    public int? UpdatedBy { get; set; }
}

public class Inventory : IAuditableEntity
{
    [Key] public int InventoryId { get; set; }
    public Guid InventoryGuid { get; set; } = Guid.NewGuid();
    public int RestaurantId { get; set; }
    public RestaurantEntity Restaurant { get; set; } = null!;
    public int IngredientId { get; set; }
    public Ingredient Ingredient { get; set; } = null!;
    public decimal QuantityOnHand { get; set; }
    public decimal ReorderLevel { get; set; }
    public DateTimeOffset? LastCountedAt { get; set; }
    public DateTimeOffset CreatedAt { get; set; } = DateTimeOffset.UtcNow;
    public int? CreatedBy { get; set; }
    public DateTimeOffset? UpdatedAt { get; set; }
    public int? UpdatedBy { get; set; }
}

public class StockTransaction : IAuditableEntity
{
    [Key] public int StockTransactionId { get; set; }
    public Guid StockTransactionGuid { get; set; } = Guid.NewGuid();
    public int InventoryId { get; set; }
    public Inventory Inventory { get; set; } = null!;
    [Required, MaxLength(30)] public string TransactionType { get; set; } = string.Empty;
    public decimal QuantityChange { get; set; }
    [MaxLength(500)] public string? Reason { get; set; }
    [MaxLength(100)] public string? ReferenceNumber { get; set; }
    public DateTimeOffset OccurredAt { get; set; } = DateTimeOffset.UtcNow;
    public DateTimeOffset CreatedAt { get; set; } = DateTimeOffset.UtcNow;
    public int? CreatedBy { get; set; }
    public DateTimeOffset? UpdatedAt { get; set; }
    public int? UpdatedBy { get; set; }
}

public class Supplier : IAuditableEntity
{
    [Key] public int SupplierId { get; set; }
    public Guid SupplierGuid { get; set; } = Guid.NewGuid();
    public int RestaurantId { get; set; }
    public RestaurantEntity Restaurant { get; set; } = null!;
    [Required, MaxLength(150)] public string Name { get; set; } = string.Empty;
    [MaxLength(254)] public string? Email { get; set; }
    [MaxLength(30)] public string? PhoneNumber { get; set; }
    [MaxLength(250)] public string? Address { get; set; }
    public bool IsActive { get; set; } = true;
    public DateTimeOffset CreatedAt { get; set; } = DateTimeOffset.UtcNow;
    public int? CreatedBy { get; set; }
    public DateTimeOffset? UpdatedAt { get; set; }
    public int? UpdatedBy { get; set; }
}

public class PurchaseOrder : IAuditableEntity
{
    [Key] public int PurchaseOrderId { get; set; }
    public Guid PurchaseOrderGuid { get; set; } = Guid.NewGuid();
    public int SupplierId { get; set; }
    public Supplier Supplier { get; set; } = null!;
    public int RestaurantId { get; set; }
    public RestaurantEntity Restaurant { get; set; } = null!;
    [Required, MaxLength(50)] public string OrderNumber { get; set; } = string.Empty;
    [Required, MaxLength(30)] public string Status { get; set; } = "draft";
    [Required, MaxLength(3)] public string CurrencyCode { get; set; } = "USD";
    public DateTimeOffset OrderedAt { get; set; } = DateTimeOffset.UtcNow;
    public DateTimeOffset? ExpectedAt { get; set; }
    public DateTimeOffset? ReceivedAt { get; set; }
    public decimal TotalAmount { get; set; }
    public DateTimeOffset CreatedAt { get; set; } = DateTimeOffset.UtcNow;
    public int? CreatedBy { get; set; }
    public DateTimeOffset? UpdatedAt { get; set; }
    public int? UpdatedBy { get; set; }
    public ICollection<PurchaseOrderItem> Items { get; set; } = new List<PurchaseOrderItem>();
}

public class PurchaseOrderItem : IAuditableEntity
{
    [Key] public int PurchaseOrderItemId { get; set; }
    public Guid PurchaseOrderItemGuid { get; set; } = Guid.NewGuid();
    public int PurchaseOrderId { get; set; }
    public PurchaseOrder PurchaseOrder { get; set; } = null!;
    public int IngredientId { get; set; }
    public Ingredient Ingredient { get; set; } = null!;
    public decimal QuantityOrdered { get; set; }
    public decimal QuantityReceived { get; set; }
    public decimal UnitCost { get; set; }
    public DateTimeOffset CreatedAt { get; set; } = DateTimeOffset.UtcNow;
    public int? CreatedBy { get; set; }
    public DateTimeOffset? UpdatedAt { get; set; }
    public int? UpdatedBy { get; set; }
}

public class RecipeItem : IAuditableEntity
{
    [Key] public int RecipeItemId { get; set; }
    public Guid RecipeItemGuid { get; set; } = Guid.NewGuid();
    public int MenuItemId { get; set; }
    public MenuItem MenuItem { get; set; } = null!;
    public int IngredientId { get; set; }
    public Ingredient Ingredient { get; set; } = null!;
    public decimal QuantityRequired { get; set; }
    [Required, MaxLength(30)] public string UnitOfMeasure { get; set; } = string.Empty;
    public DateTimeOffset CreatedAt { get; set; } = DateTimeOffset.UtcNow;
    public int? CreatedBy { get; set; }
    public DateTimeOffset? UpdatedAt { get; set; }
    public int? UpdatedBy { get; set; }
}
