using System.ComponentModel.DataAnnotations;
using Eato.Api.DataContexts.DataModels.Common;
using Eato.Api.DataContexts.DataModels.Restaurant;
using Eato.Api.DataContexts.DataModels.SystemManagement;
using RestaurantEntity = Eato.Api.DataContexts.DataModels.Restaurant.Restaurant;

namespace Eato.Api.DataContexts.DataModels.Menu;

public class MenuCategory : IAuditableEntity
{
    [Key] public int MenuCategoryId { get; set; }
    public Guid MenuCategoryGuid { get; set; } = Guid.NewGuid();
    public int RestaurantId { get; set; }
    public RestaurantEntity Restaurant { get; set; } = null!;
    [Required, MaxLength(120)] public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public int DisplayOrder { get; set; }
    public bool IsActive { get; set; } = true;
    public DateTimeOffset CreatedAt { get; set; } = DateTimeOffset.UtcNow;
    public int? CreatedBy { get; set; }
    public DateTimeOffset? UpdatedAt { get; set; }
    public int? UpdatedBy { get; set; }
    public ICollection<MenuItem> MenuItems { get; set; } = new List<MenuItem>();
}

public class MenuItem : IAuditableEntity
{
    [Key] public int MenuItemId { get; set; }
    public Guid MenuItemGuid { get; set; } = Guid.NewGuid();
    public int RestaurantId { get; set; }
    public RestaurantEntity Restaurant { get; set; } = null!;
    public int MenuCategoryId { get; set; }
    public MenuCategory MenuCategory { get; set; } = null!;
    [Required, MaxLength(180)] public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    [Required, MaxLength(24)] public string FoodType { get; set; } = "unspecified";
    public decimal BasePrice { get; set; }
    public int DisplayOrder { get; set; }
    public bool IsAvailable { get; set; } = true;
    public bool IsActive { get; set; } = true;
    public DateTimeOffset CreatedAt { get; set; } = DateTimeOffset.UtcNow;
    public int? CreatedBy { get; set; }
    public DateTimeOffset? UpdatedAt { get; set; }
    public int? UpdatedBy { get; set; }
    public ICollection<MenuItemImage> Images { get; set; } = new List<MenuItemImage>();
    public ICollection<MenuItemVariant> Variants { get; set; } = new List<MenuItemVariant>();
}

public class MenuItemImage : IAuditableEntity
{
    [Key] public int MenuItemImageId { get; set; }
    public Guid MenuItemImageGuid { get; set; } = Guid.NewGuid();
    public int MenuItemId { get; set; }
    public MenuItem MenuItem { get; set; } = null!;
    public int FileAttachmentId { get; set; }
    public FileAttachment FileAttachment { get; set; } = null!;
    [MaxLength(250)] public string? AltText { get; set; }
    public int DisplayOrder { get; set; }
    public bool IsPrimary { get; set; }
    public DateTimeOffset CreatedAt { get; set; } = DateTimeOffset.UtcNow;
    public int? CreatedBy { get; set; }
    public DateTimeOffset? UpdatedAt { get; set; }
    public int? UpdatedBy { get; set; }
}

public class MenuItemVariant : IAuditableEntity
{
    [Key] public int MenuItemVariantId { get; set; }
    public Guid MenuItemVariantGuid { get; set; } = Guid.NewGuid();
    public int MenuItemId { get; set; }
    public MenuItem MenuItem { get; set; } = null!;
    [Required, MaxLength(120)] public string Name { get; set; } = string.Empty;
    public decimal PriceAdjustment { get; set; }
    public bool IsActive { get; set; } = true;
    public int DisplayOrder { get; set; }
    public DateTimeOffset CreatedAt { get; set; } = DateTimeOffset.UtcNow;
    public int? CreatedBy { get; set; }
    public DateTimeOffset? UpdatedAt { get; set; }
    public int? UpdatedBy { get; set; }
}

public class AddOnGroup : IAuditableEntity
{
    [Key] public int AddOnGroupId { get; set; }
    public Guid AddOnGroupGuid { get; set; } = Guid.NewGuid();
    public int RestaurantId { get; set; }
    public RestaurantEntity Restaurant { get; set; } = null!;
    [Required, MaxLength(120)] public string Name { get; set; } = string.Empty;
    public bool IsRequired { get; set; }
    public short MinimumSelections { get; set; }
    public short MaximumSelections { get; set; } = 1;
    public bool IsActive { get; set; } = true;
    public DateTimeOffset CreatedAt { get; set; } = DateTimeOffset.UtcNow;
    public int? CreatedBy { get; set; }
    public DateTimeOffset? UpdatedAt { get; set; }
    public int? UpdatedBy { get; set; }
    public ICollection<AddOn> AddOns { get; set; } = new List<AddOn>();
}

public class AddOn : IAuditableEntity
{
    [Key] public int AddOnId { get; set; }
    public Guid AddOnGuid { get; set; } = Guid.NewGuid();
    public int RestaurantId { get; set; }
    public RestaurantEntity Restaurant { get; set; } = null!;
    public int AddOnGroupId { get; set; }
    public AddOnGroup AddOnGroup { get; set; } = null!;
    [Required, MaxLength(120)] public string Name { get; set; } = string.Empty;
    public decimal Price { get; set; }
    public bool IsActive { get; set; } = true;
    public int DisplayOrder { get; set; }
    public DateTimeOffset CreatedAt { get; set; } = DateTimeOffset.UtcNow;
    public int? CreatedBy { get; set; }
    public DateTimeOffset? UpdatedAt { get; set; }
    public int? UpdatedBy { get; set; }
}

public class MenuItemAddOnGroup : IAuditableEntity
{
    [Key] public int MenuItemAddOnGroupId { get; set; }
    public Guid MenuItemAddOnGroupGuid { get; set; } = Guid.NewGuid();
    public int RestaurantId { get; set; }
    public int MenuItemId { get; set; }
    public MenuItem MenuItem { get; set; } = null!;
    public int AddOnGroupId { get; set; }
    public AddOnGroup AddOnGroup { get; set; } = null!;
    public int DisplayOrder { get; set; }
    public DateTimeOffset CreatedAt { get; set; } = DateTimeOffset.UtcNow;
    public int? CreatedBy { get; set; }
    public DateTimeOffset? UpdatedAt { get; set; }
    public int? UpdatedBy { get; set; }
}

public class MenuItemAvailability : IAuditableEntity
{
    [Key] public int MenuItemAvailabilityId { get; set; }
    public Guid MenuItemAvailabilityGuid { get; set; } = Guid.NewGuid();
    public int RestaurantId { get; set; }
    public RestaurantEntity Restaurant { get; set; } = null!;
    public int MenuItemId { get; set; }
    public MenuItem MenuItem { get; set; } = null!;
    public short DayOfWeek { get; set; }
    public TimeOnly? AvailableFrom { get; set; }
    public TimeOnly? AvailableUntil { get; set; }
    public bool IsAvailable { get; set; } = true;
    public DateTimeOffset CreatedAt { get; set; } = DateTimeOffset.UtcNow;
    public int? CreatedBy { get; set; }
    public DateTimeOffset? UpdatedAt { get; set; }
    public int? UpdatedBy { get; set; }
}
