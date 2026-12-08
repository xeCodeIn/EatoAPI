using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

public class EmailVerificationToken
{
    [Key]
    public int EmailVerificationTokenId { get; set; }
    public Guid EmailVerificationTokenGuid { get; set; } = Guid.NewGuid();
    
    [Required]
    public int UserId { get; set; }
    
    [ForeignKey("UserId")]
    public User User { get; set; } = null!;
    
    [Required]
    public string HashedCode { get; set; } = string.Empty;
    
    [Required]
    public DateTimeOffset ExpiresAt { get; set; }
    
    public bool IsUsed { get; set; } = false;
}
