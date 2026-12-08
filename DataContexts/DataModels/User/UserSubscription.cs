using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Eato.Api.DataContexts.DataModels.Common;

namespace Eato.Api.DataContexts.DataModels.User;

[Table("Subscriptions")]
public class UserSubscription
{
	[Key]
	public int SubscriptionId { get; set; }
    public Guid SubscriptionGuid { get; set; } = Guid.NewGuid();

	[Required]
	[MaxLength(50)]
	public string PlanCode { get; set; } = "PREMIUM";

    public int StatusId {get;set;}
    [ForeignKey("StatusId")]
    public Status Status {get;set;} = null!;

	public DateTime StartDate { get; set; }

	public DateTime? EndDate { get; set; }

	public bool AutoRenew { get; set; }

	public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

	public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
}
