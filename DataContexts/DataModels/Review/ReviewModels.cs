using System.ComponentModel.DataAnnotations;
using Eato.Api.DataContexts.DataModels.Common;
using Eato.Api.DataContexts.DataModels.SystemManagement;
using Eato.Api.DataContexts.DataModels.Restaurant;
using RestaurantEntity = Eato.Api.DataContexts.DataModels.Restaurant.Restaurant;
using UserEntity = global::User;

namespace Eato.Api.DataContexts.DataModels.Review;

public class Review : IAuditableEntity
{
    [Key] public int ReviewId { get; set; }
    public Guid ReviewGuid { get; set; } = Guid.NewGuid();
    public int CustomerUserId { get; set; }
    public UserEntity Customer { get; set; } = null!;
    public int OrderId { get; set; }
    public Eato.Api.DataContexts.DataModels.Order.Order Order { get; set; } = null!;
    public int RestaurantId { get; set; }
    public RestaurantEntity Restaurant { get; set; } = null!;
    public short Rating { get; set; }
    public short? DeliveryRating { get; set; }
    public string? Comment { get; set; }
    [Required, MaxLength(20)] public string Status { get; set; } = "published";
    public DateTimeOffset CreatedAt { get; set; } = DateTimeOffset.UtcNow;
    public int? CreatedBy { get; set; }
    public DateTimeOffset? UpdatedAt { get; set; }
    public int? UpdatedBy { get; set; }
    public ICollection<ReviewImage> Images { get; set; } = new List<ReviewImage>();
    public ICollection<ReviewResponse> Responses { get; set; } = new List<ReviewResponse>();
}

public class ReviewImage : IAuditableEntity
{
    [Key] public int ReviewImageId { get; set; }
    public Guid ReviewImageGuid { get; set; } = Guid.NewGuid();
    public int ReviewId { get; set; }
    public Review Review { get; set; } = null!;
    public int FileAttachmentId { get; set; }
    public FileAttachment FileAttachment { get; set; } = null!;
    public int DisplayOrder { get; set; }
    public DateTimeOffset CreatedAt { get; set; } = DateTimeOffset.UtcNow;
    public int? CreatedBy { get; set; }
    public DateTimeOffset? UpdatedAt { get; set; }
    public int? UpdatedBy { get; set; }
}

public class ReviewResponse : IAuditableEntity
{
    [Key] public int ReviewResponseId { get; set; }
    public Guid ReviewResponseGuid { get; set; } = Guid.NewGuid();
    public int ReviewId { get; set; }
    public Review Review { get; set; } = null!;
    [Required] public string Response { get; set; } = string.Empty;
    public DateTimeOffset CreatedAt { get; set; } = DateTimeOffset.UtcNow;
    public int? CreatedBy { get; set; }
    public DateTimeOffset? UpdatedAt { get; set; }
    public int? UpdatedBy { get; set; }
}
