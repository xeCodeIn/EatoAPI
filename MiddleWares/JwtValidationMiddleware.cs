using System.Security.Claims;
using Eato.Api.SharedLib;

namespace Eato.Api.MiddleWares;

public class JwtValidationMiddleware
{
    private readonly RequestDelegate _next;

    public JwtValidationMiddleware(RequestDelegate next)
    {
        _next = next;
    }

    public async Task Invoke(HttpContext context)
    {
        if (context.User?.Identity?.IsAuthenticated == true)
        {
            var userGuidValue = context.User.FindFirstValue(ClaimTypes.NameIdentifier)
                ?? context.User.FindFirstValue("UserGuid");

            if (!Guid.TryParse(userGuidValue, out _))
            {
                context.Response.StatusCode = StatusCodes.Status401Unauthorized;
                await context.Response.WriteAsJsonAsync(
                    new ApiResponse<object>(null, "Invalid authentication token.")
                    {
                        IsSuccess = false,
                        Error = new ApiError
                        {
                            ErrorCode = "INVALID_TOKEN",
                            Message = "Authenticated token is missing a valid user id claim."
                        }
                    });
                return;
            }
        }

        await _next(context);
    }
}
