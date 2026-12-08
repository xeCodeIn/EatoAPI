namespace Eato.Api.DataContexts.DataModels.Common;
using System.ComponentModel.DataAnnotations;

public class Status
{
    [Key]
    public int StatusId { get; set; }
    public Guid StatusGuid { get; set; } = Guid.NewGuid();
    [Required]
    public string StatusName { get; set; } = string.Empty;
}
