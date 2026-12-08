using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using Eato.Api.Enums;

namespace Eato.Api.Services.Auth;

public interface ICurrentUserService
{
    int? UserId { get; }
    Guid? UserGuid { get; }
    string? Email { get; }
    bool IsAuthenticated { get; }
    SubscriptionLevelEnum SubscriptionLevel { get; }
}

public class CurrentUserService : ICurrentUserService
{
    private readonly IHttpContextAccessor _httpContextAccessor;

    public CurrentUserService(IHttpContextAccessor httpContextAccessor)
    {
        _httpContextAccessor = httpContextAccessor;
    }

    public bool IsAuthenticated => _httpContextAccessor.HttpContext?.User?.Identity?.IsAuthenticated == true;

    public SubscriptionLevelEnum SubscriptionLevel
    {
        get
        {
            var level = _httpContextAccessor.HttpContext?.User?.FindFirstValue("Subscription_level");
            return Enum.TryParse<SubscriptionLevelEnum>(level, true, out var subscriptionLevel) &&
                Enum.IsDefined(subscriptionLevel)
                ? subscriptionLevel
                : SubscriptionLevelEnum.Basic;
        }
    }

    public int? UserId
    {
        get
        {
            if (!IsAuthenticated)
            {
                return null;
            }

            var userIntIdValue = _httpContextAccessor.HttpContext?.User?.FindFirstValue("UserId");
            return int.TryParse(userIntIdValue, out var userIntId) ? userIntId : null;
        }
    }

    public Guid? UserGuid
    {
        get
        {
            if (!IsAuthenticated)
            {
                return null;
            }

            var userIdValue = _httpContextAccessor.HttpContext?.User?.FindFirstValue(ClaimTypes.NameIdentifier)
                ?? _httpContextAccessor.HttpContext?.User?.FindFirstValue("UserGuid")
                ?? _httpContextAccessor.HttpContext?.User?.FindFirstValue(JwtRegisteredClaimNames.Sub);

            return Guid.TryParse(userIdValue, out var userGuid) ? userGuid : null;
        }
    }

    public string? Email
    {
        get
        {
            if (!IsAuthenticated)
            {
                return null;
            }

            return _httpContextAccessor.HttpContext?.User?.FindFirstValue(ClaimTypes.Email)
                ?? _httpContextAccessor.HttpContext?.User?.FindFirstValue(JwtRegisteredClaimNames.Email);
        }
    }
}
