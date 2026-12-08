

namespace Eato.Api.MiddleWares;
using Eato.Api.AppException;
using Eato.Api.SharedLib;

public class ExceptionMiddleware
{
    private readonly RequestDelegate _next;

    public ExceptionMiddleware(RequestDelegate next)
    {
        _next = next;
    }

    public async Task Invoke(HttpContext context)
    {
        try
        {
            await _next(context);
        }
        catch (AppException ex)
        {
            context.Response.StatusCode = 409; //conflict

            await context.Response.WriteAsJsonAsync(
                new ApiResponse<object>(null, ex.Message)
                {
                    IsSuccess = false,
                    Message = "App Exception Occurred",
                    Error = new ApiError
                    {
                        ErrorCode = ex.ErrorCode,
                        Message = ex.Message
                    }
                });
        }
        catch (Exception ex)
        {
            context.Response.StatusCode = 500;

            await context.Response.WriteAsJsonAsync(
                new ApiResponse<object>(null, "Internal Server Error")
                {
                    IsSuccess = false,
                    Error = new ApiError
                    {
                        ErrorCode = "INTERNAL_ERROR",
                        Message = ex.Message
                    }
                });
        }
    }
}