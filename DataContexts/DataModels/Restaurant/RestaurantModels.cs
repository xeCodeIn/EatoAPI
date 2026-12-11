using System.ComponentModel.DataAnnotations;
using Eato.Api.DataContexts.DataModels.Common;
using Eato.Api.DataContexts.DataModels.Menu;
using Eato.Api.DataContexts.DataModels.SystemManagement;
using UserEntity = global::User;

namespace Eato.Api.DataContexts.DataModels.Restaurant;


//Master Restaurant Table, Wil have user mapping , Since user will be Adding restaurents
//Each restaurant will have multiple staff, operating hours, holidays, settings, documents, approvals, and bank accounts
public class Restaurant : IAuditableEntity
{
    [Key] public int RestaurantId { get; set; }
    public Guid RestaurantGuid { get; set; } = Guid.NewGuid();
    public int UserId { get; set; }
    public UserEntity User { get; set; } = null!;
    [Required, MaxLength(150)] public string Name { get; set; } = string.Empty;
    [Required, MaxLength(160)] public string Slug { get; set; } = string.Empty;
    [MaxLength(180)] public string? LegalName { get; set; }
    public string? Description { get; set; }
    [MaxLength(30)] public string? PhoneNumber { get; set; }
    [MaxLength(254)] public string? Email { get; set; }
    [MaxLength(30)] public string? FssaiLicenseNumber { get; set; }
    [MaxLength(30)] public string? GstNumber { get; set; }
    [Required, MaxLength(30)] public string RegistrationStatus { get; set; } = "pending";
    [Required, MaxLength(30)] public string ApprovalStatus { get; set; } = "pending";
    [Required, MaxLength(250)] public string AddressLine1 { get; set; } = string.Empty;
    [MaxLength(250)] public string? AddressLine2 { get; set; }
    [Required, MaxLength(100)] public string City { get; set; } = string.Empty;
    [MaxLength(100)] public string? StateOrProvince { get; set; }
    [MaxLength(20)] public string? PostalCode { get; set; }
    [Required, MaxLength(2)] public string CountryCode { get; set; } = string.Empty;
    public decimal? Latitude { get; set; }
    public decimal? Longitude { get; set; }
    [Required, MaxLength(3)] public string CurrencyCode { get; set; } = "USD";
    [Required, MaxLength(80)] public string TimeZoneId { get; set; } = "UTC";
    public bool IsActive { get; set; } = true;
    public bool IsDeleted { get; set; }
    public DateTimeOffset CreatedAt { get; set; } = DateTimeOffset.UtcNow;
    public int? CreatedBy { get; set; }
    public DateTimeOffset? UpdatedAt { get; set; }
    public int? UpdatedBy { get; set; }
    public ICollection<RestaurantStaff> Staff { get; set; } = new List<RestaurantStaff>();
    public ICollection<RestaurantOperatingHour> OperatingHours { get; set; } = new List<RestaurantOperatingHour>();
    public ICollection<RestaurantHoliday> Holidays { get; set; } = new List<RestaurantHoliday>();
    public ICollection<RestaurantSetting> Settings { get; set; } = new List<RestaurantSetting>();
    public ICollection<RestaurantDocument> Documents { get; set; } = new List<RestaurantDocument>();
    public ICollection<RestaurantApproval> Approvals { get; set; } = new List<RestaurantApproval>();
    public ICollection<RestaurantBankAccount> BankAccounts { get; set; } = new List<RestaurantBankAccount>();
    public ICollection<MenuItem> MenuItems { get; set; } = new List<MenuItem>();
}

//restaurent Owner can assign new User as thire temp manager or give access to mange data or organise
//Instead sharing their credential.
public class RestaurantStaff : IAuditableEntity
{
    [Key] public int RestaurantStaffId { get; set; }
    public Guid RestaurantStaffGuid { get; set; } = Guid.NewGuid();
    public int RestaurantId { get; set; }
    public Restaurant Restaurant { get; set; } = null!;
    public int UserId { get; set; }
    public UserEntity User { get; set; } = null!;
    [Required, MaxLength(50)] public string Role { get; set; } = string.Empty;
    public bool IsActive { get; set; } = true;
    public DateTimeOffset CreatedAt { get; set; } = DateTimeOffset.UtcNow;
    public int? CreatedBy { get; set; }
    public DateTimeOffset? UpdatedAt { get; set; }
    public int? UpdatedBy { get; set; }
}

//Operating hours for each restaurant, specifying the day of the week, segment index, and opening/closing times.
public class RestaurantOperatingHour : IAuditableEntity
{
    [Key] public int RestaurantOperatingHourId { get; set; }
    public Guid RestaurantOperatingHourGuid { get; set; } = Guid.NewGuid();
    public int RestaurantId { get; set; }
    public Restaurant Restaurant { get; set; } = null!;
    public short DayOfWeek { get; set; }
    public short SegmentIndex { get; set; }
    public TimeOnly? OpensAt { get; set; }
    public TimeOnly? ClosesAt { get; set; }
    public bool IsClosed { get; set; }
    public DateTimeOffset CreatedAt { get; set; } = DateTimeOffset.UtcNow;
    public int? CreatedBy { get; set; }
    public DateTimeOffset? UpdatedAt { get; set; }
    public int? UpdatedBy { get; set; }
}

//Holidays for each restaurant, specifying the date, name, and opening/closing times.
public class RestaurantHoliday : IAuditableEntity
{
    [Key] public int RestaurantHolidayId { get; set; }
    public Guid RestaurantHolidayGuid { get; set; } = Guid.NewGuid();
    public int RestaurantId { get; set; }
    public Restaurant Restaurant { get; set; } = null!;
    public DateOnly HolidayDate { get; set; }
    [Required, MaxLength(120)] public string Name { get; set; } = string.Empty;
    public bool IsClosed { get; set; } = true;
    public TimeOnly? OpensAt { get; set; }
    public TimeOnly? ClosesAt { get; set; }
    public DateTimeOffset CreatedAt { get; set; } = DateTimeOffset.UtcNow;
    public int? CreatedBy { get; set; }
    public DateTimeOffset? UpdatedAt { get; set; }
    public int? UpdatedBy { get; set; }
}

//Custom Settings for each restaurant, specifying key-value pairs and their active status.
public class RestaurantSetting : IAuditableEntity
{
    [Key] public int RestaurantSettingId { get; set; }
    public Guid RestaurantSettingGuid { get; set; } = Guid.NewGuid();
    public int RestaurantId { get; set; }
    public Restaurant Restaurant { get; set; } = null!;
    [Required, MaxLength(100)] public string SettingKey { get; set; } = string.Empty;
    public string? SettingValue { get; set; }
    public bool IsActive { get; set; } = true;
    public DateTimeOffset CreatedAt { get; set; } = DateTimeOffset.UtcNow;
    public int? CreatedBy { get; set; }
    public DateTimeOffset? UpdatedAt { get; set; }
    public int? UpdatedBy { get; set; }
}

//For Saving restaurent registartion documnet Supporting files, Eg : Fssai certificate etc.
public class RestaurantDocument : IAuditableEntity
{
    [Key] public int RestaurantDocumentId { get; set; }
    public Guid RestaurantDocumentGuid { get; set; } = Guid.NewGuid();
    public int RestaurantId { get; set; }
    public Restaurant Restaurant { get; set; } = null!;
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


//restaurent cannot be added Without any Approval from  Eato Platform Admin aftre verifying they will approve 
//Approval records for each restaurant, specifying the reviewer, status, notes, and timestamps.
public class RestaurantApproval : IAuditableEntity
{
    [Key] public int RestaurantApprovalId { get; set; }
    public Guid RestaurantApprovalGuid { get; set; } = Guid.NewGuid();
    public int RestaurantId { get; set; }
    public Restaurant Restaurant { get; set; } = null!;
    public int? ReviewedByUserId { get; set; }
    public UserEntity? ReviewedByUser { get; set; }
    [Required, MaxLength(30)] public string Status { get; set; } = "pending";
    [MaxLength(1000)] public string? Notes { get; set; }
    public DateTimeOffset? ReviewedAt { get; set; }
    public DateTimeOffset CreatedAt { get; set; } = DateTimeOffset.UtcNow;
    public int? CreatedBy { get; set; }
    public DateTimeOffset? UpdatedAt { get; set; }
    public int? UpdatedBy { get; set; }
}

//Bank Account Details mapped with Restaurent.
public class RestaurantBankAccount : IAuditableEntity
{
    [Key] public int RestaurantBankAccountId { get; set; }
    public Guid RestaurantBankAccountGuid { get; set; } = Guid.NewGuid();
    public int RestaurantId { get; set; }
    public Restaurant Restaurant { get; set; } = null!;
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
