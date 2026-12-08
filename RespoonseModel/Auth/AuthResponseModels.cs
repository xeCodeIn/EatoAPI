namespace Eato.Api.RespoonseModel.Auth;

public class EmailVerificationResponseModel
{
    public string AccessToken { get; set; } = string.Empty;
    public string RefreshToken { get; set; } = string.Empty;
}

public class AuthTokenResponseModel
{
    public string AccessToken { get; set; } = string.Empty;
    public string RefreshToken { get; set; } = string.Empty;
    public DateTimeOffset AccessTokenExpiresAt { get; set; }
    public DateTimeOffset RefreshTokenExpiresAt { get; set; }
}

public class UserRegistrationResponseModel
{
    public Guid VerificationToken {get;set;}
    
}
