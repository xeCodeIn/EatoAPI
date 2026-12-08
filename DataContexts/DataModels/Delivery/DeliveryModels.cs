using System.ComponentModel.DataAnnotations;
using Eato.Api.DataContexts.DataModels.Common;
using Eato.Api.DataContexts.DataModels.Order;
using Eato.Api.DataContexts.DataModels.Restaurant;
using Eato.Api.DataContexts.DataModels.SystemManagement;
using OrderEntity = Eato.Api.DataContexts.DataModels.Order.Order;
using RestaurantEntity = Eato.Api.DataContexts.DataModels.Restaurant.Restaurant;
using UserEntity = global::User;

namespace Eato.Api.DataContexts.DataModels.Delivery;

public static class DeliveryAssignmentStatuses
{
    public const string Assigned = "Assigned";
    public const string Accepted = "Accepted";
    public const string Rejected = "Rejected";
    public const string ArrivedAtRestaurant = "ArrivedAtRestaurant";
    public const string PickedUp = "PickedUp";
    public const string OnTheWay = "OnTheWay";
    public const string ArrivedAtCustomer = "ArrivedAtCustomer";
    public const string Delivered = "Delivered";
    public const string Cancelled = "Cancelled";
}

//User can be any , May be a single user , or a Restaurent partner , or can be  work as delivery Agent
//All works in single app, if they opt for being a delivery partner they can choose to register as one.
//Delivery partners can be assigned to orders and their status and availability are tracked.
//Each delivery assignment records the order, delivery partner, status, and timestamps.
//Delivery tracking records the location and status updates for each delivery assignment.
public class DeliveryPartner : IAuditableEntity
{
    [Key] public int DeliveryPartnerId { get; set; }
    public Guid DeliveryPartnerGuid { get; set; } = Guid.NewGuid();
    public int UserId { get; set; }
    public UserEntity User { get; set; } = null!;
    [MaxLength(50)] public string? VehicleType { get; set; }
    [MaxLength(50)] public string? VehicleRegistration { get; set; }
    [MaxLength(50)] public string? DrivingLicenseNumber { get; set; }
    [Required, MaxLength(30)] public string RegistrationStatus { get; set; } = "pending";
    [Required, MaxLength(30)] public string VerificationStatus { get; set; } = "pending";
    public bool IsAvailable { get; set; } = true;
    public bool IsActive { get; set; } = true;
    public DateTimeOffset CreatedAt { get; set; } = DateTimeOffset.UtcNow;
    public int? CreatedBy { get; set; }
    public DateTimeOffset? UpdatedAt { get; set; }
    public int? UpdatedBy { get; set; }
    public ICollection<DeliveryAssignment> Assignments { get; set; } = new List<DeliveryAssignment>();
    public ICollection<DeliveryPartnerDocument> Documents { get; set; } = new List<DeliveryPartnerDocument>();
    public ICollection<DeliveryPartnerAvailability> Availability { get; set; } = new List<DeliveryPartnerAvailability>();
    public ICollection<DeliveryPartnerStatusHistory> StatusHistory { get; set; } = new List<DeliveryPartnerStatusHistory>();
    public ICollection<DeliveryPartnerBankAccount> BankAccounts { get; set; } = new List<DeliveryPartnerBankAccount>();
}

public class DeliveryAssignment : IAuditableEntity
{
    [Key] public int DeliveryAssignmentId { get; set; }
    public Guid DeliveryAssignmentGuid { get; set; } = Guid.NewGuid();
    public int OrderId { get; set; }
    public OrderEntity Order { get; set; } = null!;
    public int DeliveryPartnerId { get; set; }
    public DeliveryPartner DeliveryPartner { get; set; } = null!;
    [Required, MaxLength(30)] public string Status { get; set; } = DeliveryAssignmentStatuses.Assigned;
    public DateTimeOffset AssignedAt { get; set; } = DateTimeOffset.UtcNow;
    public DateTimeOffset? AcceptedAt { get; set; }
    public DateTimeOffset? RejectedAt { get; set; }
    public DateTimeOffset? ArrivedAtRestaurant { get; set; }
    public DateTimeOffset? PickedUpAt { get; set; }
    public DateTimeOffset? ArrivedAtCustomer { get; set; }
    public DateTimeOffset? DeliveredAt { get; set; }
    [MaxLength(500)] public string? RejectionReason { get; set; }
    public DateTimeOffset CreatedAt { get; set; } = DateTimeOffset.UtcNow;
    public int? CreatedBy { get; set; }
    public DateTimeOffset? UpdatedAt { get; set; }
    public int? UpdatedBy { get; set; }
    public ICollection<DeliveryTracking> Tracking { get; set; } = new List<DeliveryTracking>();
}

public class DeliveryTracking : IAuditableEntity
{
    [Key] public int DeliveryTrackingId { get; set; }
    public Guid DeliveryTrackingGuid { get; set; } = Guid.NewGuid();
    public int DeliveryAssignmentId { get; set; }
    public DeliveryAssignment DeliveryAssignment { get; set; } = null!;
    public decimal Latitude { get; set; }
    public decimal Longitude { get; set; }
    public decimal? AccuracyMeters { get; set; }
    public DateTimeOffset RecordedAt { get; set; } = DateTimeOffset.UtcNow;
    [MaxLength(30)] public string? Status { get; set; }
    public DateTimeOffset CreatedAt { get; set; } = DateTimeOffset.UtcNow;
    public int? CreatedBy { get; set; }
    public DateTimeOffset? UpdatedAt { get; set; }
    public int? UpdatedBy { get; set; }
}

public class DeliveryZone : IAuditableEntity
{
    [Key] public int DeliveryZoneId { get; set; }
    public Guid DeliveryZoneGuid { get; set; } = Guid.NewGuid();
    public int RestaurantId { get; set; }
    public RestaurantEntity Restaurant { get; set; } = null!;
    [Required, MaxLength(120)] public string Name { get; set; } = string.Empty;
    public decimal? RadiusKilometers { get; set; }
    public string? BoundaryGeoJson { get; set; }
    public bool IsActive { get; set; } = true;
    public DateTimeOffset CreatedAt { get; set; } = DateTimeOffset.UtcNow;
    public int? CreatedBy { get; set; }
    public DateTimeOffset? UpdatedAt { get; set; }
    public int? UpdatedBy { get; set; }
    public ICollection<DeliveryCharge> Charges { get; set; } = new List<DeliveryCharge>();
}

public class DeliveryCharge : IAuditableEntity
{
    [Key] public int DeliveryChargeId { get; set; }
    public Guid DeliveryChargeGuid { get; set; } = Guid.NewGuid();
    public int DeliveryZoneId { get; set; }
    public DeliveryZone DeliveryZone { get; set; } = null!;
    public decimal MinimumOrderAmount { get; set; }
    public decimal DeliveryFee { get; set; }
    public decimal? FreeDeliveryThreshold { get; set; }
    public DateTimeOffset EffectiveFrom { get; set; }
    public DateTimeOffset? EffectiveUntil { get; set; }
    public bool IsActive { get; set; } = true;
    public DateTimeOffset CreatedAt { get; set; } = DateTimeOffset.UtcNow;
    public int? CreatedBy { get; set; }
    public DateTimeOffset? UpdatedAt { get; set; }
    public int? UpdatedBy { get; set; }
}

public class DeliveryPartnerDocument : IAuditableEntity
{
    [Key] public int DeliveryPartnerDocumentId { get; set; }
    public Guid DeliveryPartnerDocumentGuid { get; set; } = Guid.NewGuid();
    public int DeliveryPartnerId { get; set; }
    public DeliveryPartner DeliveryPartner { get; set; } = null!;
    public int FileAttachmentId { get; set; }
    public FileAttachment FileAttachment { get; set; } = null!;
    [Required, MaxLength(50)] public string DocumentType { get; set; } = string.Empty;
    [MaxLength(100)] public string? DocumentNumber { get; set; }
    [Required, MaxLength(30)] public string Status { get; set; } = "pending";
    public DateTimeOffset? ExpiresAt { get; set; }
    public DateTimeOffset? VerifiedAt { get; set; }
    public DateTimeOffset CreatedAt { get; set; } = DateTimeOffset.UtcNow;
    public int? CreatedBy { get; set; }
    public DateTimeOffset? UpdatedAt { get; set; }
    public int? UpdatedBy { get; set; }
}

public class DeliveryPartnerAvailability : IAuditableEntity
{
    [Key] public int DeliveryPartnerAvailabilityId { get; set; }
    public Guid DeliveryPartnerAvailabilityGuid { get; set; } = Guid.NewGuid();
    public int DeliveryPartnerId { get; set; }
    public DeliveryPartner DeliveryPartner { get; set; } = null!;
    public DateTimeOffset AvailableFrom { get; set; }
    public DateTimeOffset? AvailableUntil { get; set; }
    public bool IsAvailable { get; set; } = true;
    public DateTimeOffset CreatedAt { get; set; } = DateTimeOffset.UtcNow;
    public int? CreatedBy { get; set; }
    public DateTimeOffset? UpdatedAt { get; set; }
    public int? UpdatedBy { get; set; }
}

public class DeliveryPartnerStatusHistory : IAuditableEntity
{
    [Key] public int DeliveryPartnerStatusHistoryId { get; set; }
    public Guid DeliveryPartnerStatusHistoryGuid { get; set; } = Guid.NewGuid();
    public int DeliveryPartnerId { get; set; }
    public DeliveryPartner DeliveryPartner { get; set; } = null!;
    [MaxLength(30)] public string? PreviousStatus { get; set; }
    [Required, MaxLength(30)] public string NewStatus { get; set; } = string.Empty;
    public DateTimeOffset ChangedAt { get; set; } = DateTimeOffset.UtcNow;
    [MaxLength(500)] public string? Note { get; set; }
    public DateTimeOffset CreatedAt { get; set; } = DateTimeOffset.UtcNow;
    public int? CreatedBy { get; set; }
    public DateTimeOffset? UpdatedAt { get; set; }
    public int? UpdatedBy { get; set; }
}

public class DeliveryPartnerBankAccount : IAuditableEntity
{
    [Key] public int DeliveryPartnerBankAccountId { get; set; }
    public Guid DeliveryPartnerBankAccountGuid { get; set; } = Guid.NewGuid();
    public int DeliveryPartnerId { get; set; }
    public DeliveryPartner DeliveryPartner { get; set; } = null!;
    [Required, MaxLength(150)] public string AccountHolderName { get; set; } = string.Empty;
    [Required, MaxLength(100)] public string BankName { get; set; } = string.Empty;
    [Required, MaxLength(50)] public string AccountNumber { get; set; } = string.Empty;
    [MaxLength(20)] public string? IfscCode { get; set; }
    [Required, MaxLength(30)] public string VerificationStatus { get; set; } = "pending";
    public bool IsPrimary { get; set; }
    public bool IsActive { get; set; } = true;
    public DateTimeOffset CreatedAt { get; set; } = DateTimeOffset.UtcNow;
    public int? CreatedBy { get; set; }
    public DateTimeOffset? UpdatedAt { get; set; }
    public int? UpdatedBy { get; set; }
}
