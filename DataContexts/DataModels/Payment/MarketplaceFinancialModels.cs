using System.ComponentModel.DataAnnotations;
using Eato.Api.DataContexts.DataModels.Common;
using Eato.Api.DataContexts.DataModels.Delivery;
using Eato.Api.DataContexts.DataModels.Order;
using Eato.Api.DataContexts.DataModels.Restaurant;
using OrderEntity = Eato.Api.DataContexts.DataModels.Order.Order;
using RestaurantEntity = Eato.Api.DataContexts.DataModels.Restaurant.Restaurant;

namespace Eato.Api.DataContexts.DataModels.Payment;

public class CommissionConfiguration : IAuditableEntity
{
    [Key] public int CommissionConfigurationId { get; set; }
    public Guid CommissionConfigurationGuid { get; set; } = Guid.NewGuid();
    public decimal CommissionPercentage { get; set; }
    public DateTimeOffset EffectiveFrom { get; set; }
    public DateTimeOffset? EffectiveUntil { get; set; }
    public bool IsActive { get; set; } = true;
    public DateTimeOffset CreatedAt { get; set; } = DateTimeOffset.UtcNow;
    public int? CreatedBy { get; set; }
    public DateTimeOffset? UpdatedAt { get; set; }
    public int? UpdatedBy { get; set; }
}

public class RestaurantCommissionSetting : IAuditableEntity
{
    [Key] public int RestaurantCommissionSettingId { get; set; }
    public Guid RestaurantCommissionSettingGuid { get; set; } = Guid.NewGuid();
    public int RestaurantId { get; set; }
    public RestaurantEntity Restaurant { get; set; } = null!;
    public decimal CommissionPercentage { get; set; }
    public DateTimeOffset EffectiveFrom { get; set; }
    public DateTimeOffset? EffectiveUntil { get; set; }
    public bool IsActive { get; set; } = true;
    public DateTimeOffset CreatedAt { get; set; } = DateTimeOffset.UtcNow;
    public int? CreatedBy { get; set; }
    public DateTimeOffset? UpdatedAt { get; set; }
    public int? UpdatedBy { get; set; }
}

public class CommissionTransaction : IAuditableEntity
{
    [Key] public int CommissionTransactionId { get; set; }
    public Guid CommissionTransactionGuid { get; set; } = Guid.NewGuid();
    public int OrderId { get; set; }
    public OrderEntity Order { get; set; } = null!;
    public int RestaurantId { get; set; }
    public RestaurantEntity Restaurant { get; set; } = null!;
    public decimal CommissionPercentageSnapshot { get; set; }
    public decimal CommissionableAmount { get; set; }
    public decimal CommissionAmount { get; set; }
    public decimal RestaurantPayableAmount { get; set; }
    public DateTimeOffset CalculatedAt { get; set; } = DateTimeOffset.UtcNow;
    public DateTimeOffset CreatedAt { get; set; } = DateTimeOffset.UtcNow;
    public int? CreatedBy { get; set; }
    public DateTimeOffset? UpdatedAt { get; set; }
    public int? UpdatedBy { get; set; }
}

public class Settlement : IAuditableEntity
{
    [Key] public int SettlementId { get; set; }
    public Guid SettlementGuid { get; set; } = Guid.NewGuid();
    public int? RestaurantId { get; set; }
    public RestaurantEntity? Restaurant { get; set; }
    public int? DeliveryPartnerId { get; set; }
    public DeliveryPartner? DeliveryPartner { get; set; }
    [Required, MaxLength(3)] public string CurrencyCode { get; set; } = "INR";
    public DateOnly PeriodStart { get; set; }
    public DateOnly PeriodEnd { get; set; }
    public decimal Amount { get; set; }
    [Required, MaxLength(30)] public string Status { get; set; } = "pending";
    public DateTimeOffset? SettledAt { get; set; }
    public DateTimeOffset CreatedAt { get; set; } = DateTimeOffset.UtcNow;
    public int? CreatedBy { get; set; }
    public DateTimeOffset? UpdatedAt { get; set; }
    public int? UpdatedBy { get; set; }
    public ICollection<SettlementTransaction> Transactions { get; set; } = new List<SettlementTransaction>();
}

public class SettlementTransaction : IAuditableEntity
{
    [Key] public int SettlementTransactionId { get; set; }
    public Guid SettlementTransactionGuid { get; set; } = Guid.NewGuid();
    public int SettlementId { get; set; }
    public Settlement Settlement { get; set; } = null!;
    [Required, MaxLength(30)] public string TransactionType { get; set; } = string.Empty;
    [Required, MaxLength(30)] public string Status { get; set; } = string.Empty;
    public decimal Amount { get; set; }
    [MaxLength(150)] public string? ProviderReference { get; set; }
    public DateTimeOffset ProcessedAt { get; set; } = DateTimeOffset.UtcNow;
    public DateTimeOffset CreatedAt { get; set; } = DateTimeOffset.UtcNow;
    public int? CreatedBy { get; set; }
    public DateTimeOffset? UpdatedAt { get; set; }
    public int? UpdatedBy { get; set; }
}
