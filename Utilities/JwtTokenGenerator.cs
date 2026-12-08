using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.IdentityModel.Tokens;

namespace Eato.Api.Utilities;

public interface IJwtTokenGenerator
{
    AccessTokenResult GenerateToken(User user);
}

public sealed record AccessTokenResult(string Token, DateTimeOffset ExpiresAt);

public class JwtTokenGenerator : IJwtTokenGenerator
{
    private readonly IConfiguration _configuration;

    public JwtTokenGenerator(IConfiguration configuration)
    {
        _configuration = configuration;
    }

    public AccessTokenResult GenerateToken(User user)
    {
        var issuer = _configuration["Jwt:Issuer"] ?? "Eato.Api";
        var audience = _configuration["Jwt:Audience"] ?? "Eato.Client";
        var key = _configuration["Jwt:Key"];
        var expiresInMinutes = int.TryParse(_configuration["Jwt:AccessTokenExpiresInMinutes"], out var accessMinutes)
            ? accessMinutes
            : (int.TryParse(_configuration["Jwt:ExpiresInMinutes"], out var fallbackMinutes) ? fallbackMinutes : 15);

        if (string.IsNullOrWhiteSpace(key))
        {
            throw new InvalidOperationException("JWT key is not configured. Set Jwt:Key in appsettings.");
        }

        if (user == null)
        {
            throw new InvalidOperationException("User details are required for token generation.");
        }

        var expiresAt = DateTimeOffset.UtcNow.AddMinutes(expiresInMinutes);
        var subscriptionLevel = user.Subscription?.PlanCode ?? string.Empty;

        var claims = new List<Claim>
        {
            new(JwtRegisteredClaimNames.Sub, user.UserGuid.ToString()),
            new(ClaimTypes.NameIdentifier, user.UserGuid.ToString()),
            new("UserGuid", user.UserGuid.ToString()),
            new("UserId", user.UserId.ToString()),
            new(ClaimTypes.Name, user.Name ?? string.Empty),
            new("UserName", user.Name ?? string.Empty),
            new("Subscription_level", subscriptionLevel),
            new(ClaimTypes.Email, user.EmailId),
            new(JwtRegisteredClaimNames.Email, user.EmailId),
            new(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString())
        };

        var securityKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(key));
        var credentials = new SigningCredentials(securityKey, SecurityAlgorithms.HmacSha256);

        var token = new JwtSecurityToken(
            issuer: issuer,
            audience: audience,
            claims: claims,
            expires: expiresAt.UtcDateTime,
            signingCredentials: credentials);

        return new AccessTokenResult(new JwtSecurityTokenHandler().WriteToken(token), expiresAt);
    }
}