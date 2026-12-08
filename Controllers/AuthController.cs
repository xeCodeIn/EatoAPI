

using Microsoft.AspNetCore.Mvc;
using Eato.Api.ExceptionEntities;
using Eato.Api.Services.Auth;
using Eato.Api.SharedLib;
using Eato.Api.AppException;
using Eato.Api.RespoonseModel.Auth;
using Eato.Api.RequestModels.Auth;
using Microsoft.AspNetCore.Authorization;

[Route("api/v1/auth/")]
public class AuthController : ControllerBase
{
    private readonly IAuthProvider _authProvider;
    private readonly ICurrentUserService _currentUserService;

    public AuthController(IAuthProvider authProvider, ICurrentUserService currentUserService)
    {
        _authProvider = authProvider;
        _currentUserService = currentUserService;
    }

    [HttpGet]
    [AllowAnonymous]
    [Route("ping")]
    public IActionResult Ping()
    {
        return Ok("Pong");
    }

    [HttpPost]
    [AllowAnonymous]
    [Route("register")]
    public async Task<ApiResponse<UserRegistrationResponseModel>> RegisterNewuser([FromBody]NewUserRequestModel newUserRequestModel)
    {
        return new ApiResponse<UserRegistrationResponseModel>(await _authProvider.RegisterUser(newUserRequestModel));
    }

    
    [HttpPost]
    [AllowAnonymous]
    [Route("verifyemail")]
    public async Task<ApiResponse<EmailVerificationResponseModel>> VerifyEmail([FromBody] EmailVerificationRequestModel model)
    {
        var response = await _authProvider.VerifyEmail(model, GetClientIpAddress(), GetUserAgent());
        return new ApiResponse<EmailVerificationResponseModel>(response);
    }

    [HttpPost]
    [AllowAnonymous]
    [Route("login")]
    public async Task<ApiResponse<AuthTokenResponseModel>> Login([FromBody] LoginRequestModel model)
    {
        var response = await _authProvider.Login(model, GetClientIpAddress(), GetUserAgent());
        return new ApiResponse<AuthTokenResponseModel>(response);
    }

    [HttpPost]
    [AllowAnonymous]
    [Route("refresh")]
    public async Task<ApiResponse<AuthTokenResponseModel>> Refresh([FromBody] RefreshTokenRequestModel model)
    {
        var response = await _authProvider.Refresh(model, GetClientIpAddress(), GetUserAgent());
        return new ApiResponse<AuthTokenResponseModel>(response);
    }

    [HttpPost]
    [Authorize]
    [Route("logout")]
    public async Task<ApiResponse<object>> Logout([FromBody] LogoutRequestModel model)
    {
        if (!_currentUserService.IsAuthenticated || !_currentUserService.UserGuid.HasValue)
        {
            throw new AppException(ExceptionEntity.InvalidCredentials, "User is not authenticated.");
        }

        await _authProvider.Logout(model, _currentUserService.UserGuid.Value);
        return new ApiResponse<object>(null, "Logged out successfully.");
    }

    private string? GetClientIpAddress()
    {
        return HttpContext.Connection.RemoteIpAddress?.ToString();
    }

    private string? GetUserAgent()
    {
        return HttpContext.Request.Headers.UserAgent.ToString();
    }
}

