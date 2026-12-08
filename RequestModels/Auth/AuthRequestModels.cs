
namespace Eato.Api.RequestModels.Auth;

using System.ComponentModel.DataAnnotations;
public class NewUserRequestModel
{
    
    [Required,EmailAddress]
    public required string EmailId {get;set;}
    [Required]
    public required string Password {get;set;}
}

public class EmailVerificationRequestModel
{
    public Guid VerificationToken { get; set; }
    public string Otp { get; set; } = string.Empty;
}

public class LoginRequestModel
{
    [Required, EmailAddress]
    public required string EmailId { get; set; }

    [Required]
    public required string Password { get; set; }

    public string? DeviceId { get; set; }

    public string? DeviceName { get; set; }
}

public class RefreshTokenRequestModel
{
    [Required]
    public required string RefreshToken { get; set; }
}

public class LogoutRequestModel
{
    public string? RefreshToken { get; set; }

    public bool LogoutFromAllDevices { get; set; }
}