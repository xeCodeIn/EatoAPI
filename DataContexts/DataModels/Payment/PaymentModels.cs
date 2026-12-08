using System.ComponentModel.DataAnnotations;
using Eato.Api.DataContexts.DataModels.Common;
using Eato.Api.DataContexts.DataModels.Order;
using OrderEntity = Eato.Api.DataContexts.DataModels.Order.Order;

namespace Eato.Api.DataContexts.DataModels.Payment;

public class PaymentMethod : IAuditableEntity
{
    [Key] public int PaymentMethodId { get; set; }
    public Guid PaymentMethodGuid { get; set; } = Guid.NewGuid();
    [Required, MaxLength(80)] public string Name { get; set; } = string.Empty;
    [Required, MaxLength(50)] public string Provider { get; set; } = string.Empty;
    public bool IsActive { get; set; } = true;
    public DateTimeOffset CreatedAt { get; set; } = DateTimeOffset.UtcNow;
    public int? CreatedBy { get; set; }
    public DateTimeOffset? UpdatedAt { get; set; }
    public int? UpdatedBy { get; set; }
}

public class Payment : IAuditableEntity
{
    [Key] public int PaymentId { get; set; }
    public Guid PaymentGuid { get; set; } = Guid.NewGuid();
    public int OrderId { get; set; }
    public OrderEntity Order { get; set; } = null!;
    public int PaymentMethodId { get; set; }
    public PaymentMethod PaymentMethod { get; set; } = null!;
    public int AttemptNumber { get; set; } = 1;
    public decimal Amount { get; set; }
    [Required, MaxLength(3)] public string CurrencyCode { get; set; } = "USD";
    [Required, MaxLength(30)] public string Status { get; set; } = "pending";
    [MaxLength(150)] public string? ProviderReference { get; set; }
    public DateTimeOffset? ProcessedAt { get; set; }
    public DateTimeOffset CreatedAt { get; set; } = DateTimeOffset.UtcNow;
    public int? CreatedBy { get; set; }
    public DateTimeOffset? UpdatedAt { get; set; }
    public int? UpdatedBy { get; set; }
    public ICollection<PaymentTransaction> Transactions { get; set; } = new List<PaymentTransaction>();
    public ICollection<PaymentRefund> Refunds { get; set; } = new List<PaymentRefund>();
}

public class PaymentRefund : IAuditableEntity
{
    [Key] public int PaymentRefundId { get; set; }
    public Guid PaymentRefundGuid { get; set; } = Guid.NewGuid();
    public int PaymentId { get; set; }
    public Payment Payment { get; set; } = null!;
    public decimal Amount { get; set; }
    [Required, MaxLength(300)] public string Reason { get; set; } = string.Empty;
    [Required, MaxLength(30)] public string Status { get; set; } = "pending";
    [MaxLength(150)] public string? ProviderReference { get; set; }
    public DateTimeOffset? RefundedAt { get; set; }
    public DateTimeOffset CreatedAt { get; set; } = DateTimeOffset.UtcNow;
    public int? CreatedBy { get; set; }
    public DateTimeOffset? UpdatedAt { get; set; }
    public int? UpdatedBy { get; set; }
}

public class PaymentTransaction : IAuditableEntity
{
    [Key] public int PaymentTransactionId { get; set; }
    public Guid PaymentTransactionGuid { get; set; } = Guid.NewGuid();
    public int PaymentId { get; set; }
    public Payment Payment { get; set; } = null!;
    [Required, MaxLength(30)] public string TransactionType { get; set; } = string.Empty;
    [Required, MaxLength(30)] public string Status { get; set; } = string.Empty;
    public decimal Amount { get; set; }
    [MaxLength(150)] public string? ProviderReference { get; set; }
    public string? ProviderResponse { get; set; }
    public DateTimeOffset ProcessedAt { get; set; } = DateTimeOffset.UtcNow;
    public DateTimeOffset CreatedAt { get; set; } = DateTimeOffset.UtcNow;
    public int? CreatedBy { get; set; }
    public DateTimeOffset? UpdatedAt { get; set; }
    public int? UpdatedBy { get; set; }
}
