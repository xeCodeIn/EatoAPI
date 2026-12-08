

using Eato.Api.AppException;
using Eato.Api.DataContexts.DataModels.User;
using Eato.Api.ExceptionEntities;
using Eato.Api.RequestModels.Auth;
using Eato.Api.RespoonseModel.Auth;
using Eato.Api.Services.Auth;
using Eato.Api.Services.Email;
using Eato.Api.Utilities;
using System.Security.Cryptography;

public interface IAuthProvider
{
    Task<UserRegistrationResponseModel> RegisterUser(NewUserRequestModel newUserRequestModel);
    Task<EmailVerificationResponseModel> VerifyEmail(EmailVerificationRequestModel model, string? ipAddress, string? userAgent);
    Task<AuthTokenResponseModel> Login(LoginRequestModel model, string? ipAddress, string? userAgent);
    Task<AuthTokenResponseModel> Refresh(RefreshTokenRequestModel model, string? ipAddress, string? userAgent);
    Task Logout(LogoutRequestModel model, Guid currentUserGuid);
}


public class AuthProvider:IAuthProvider
{
    private readonly IAuthService _authService;
    private readonly ICryptography _cryptography;
    private readonly IEmailService _emailService;
    private readonly IJwtTokenGenerator _jwtTokenGenerator;
    private readonly IConfiguration _configuration;

    public AuthProvider(
        IAuthService authService,
        ICryptography cryptography,
        IEmailService emailService,
        IJwtTokenGenerator jwtTokenGenerator,
        IConfiguration configuration)
    {
        _authService = authService;
        _cryptography = cryptography;
        _emailService = emailService;
        _jwtTokenGenerator = jwtTokenGenerator;
        _configuration = configuration;
    }

    #region Public Methods

    public async Task<UserRegistrationResponseModel> RegisterUser(NewUserRequestModel newUserRequestModel)
    {
        if (_authService.EmailExists(newUserRequestModel.EmailId))
        {
            throw new AppException(ExceptionEntity.EmailAlreadyExist);
        }
        var passwordHash = _cryptography.HashValue(newUserRequestModel.Password);
        var user = new User
        {
            EmailId = newUserRequestModel.EmailId,
            PasswordHash = passwordHash,
            UserRoles = new List<UserRole> { new() { RoleId = 3 } },
            StatusId = AppStatus.PENDING_VERIFICATION.StatusId,
            AddedOn = DateTimeOffset.UtcNow
        };

        var createdUser = _authService.AddUser(user) ?? throw new AppException(ExceptionEntity.InternalError, "Failed to save user details. Please try again later.");

        // Generate and send OTP
        string otp = _authService.GenerateOTP();
        string hashedOtp = _cryptography.HashValue(otp);

        var emailToken = await _authService.AddEmailVerificationToken(createdUser.UserId, hashedOtp) ?? throw new AppException(ExceptionEntity.InternalError, "Failed to generate verification OTP.");

        // Send email with OTP
        string emailBody = $@"
            <h2>Welcome to Eato!</h2>
            <p>Your email verification code is:</p>
            <h1>{otp}</h1>
            <p>This code will expire in 5 minutes.</p>
            <p>Please use this code to verify your email address.</p>";

        var emailSent = await _emailService.SendEmailAsync(newUserRequestModel.EmailId, "Email Verification Code", emailBody);

        if (emailSent)
        {
            return new UserRegistrationResponseModel
            {
                VerificationToken = emailToken.EmailVerificationTokenGuid,
            };
        }
        else
        {
            throw new AppException(ExceptionEntity.InternalError, "Failed to send verification email. Please try again later.");
        }
    }

    public async Task<EmailVerificationResponseModel> VerifyEmail(EmailVerificationRequestModel model, string? ipAddress, string? userAgent)
    {
        if (model == null || string.IsNullOrWhiteSpace(model.Otp) || model.VerificationToken == Guid.Empty)
        {
            throw new AppException(ExceptionEntity.InternalError, "Verification token and OTP required.");
        }

        var token = _authService.VerifyOTP(model.VerificationToken, model.Otp)
            ?? throw new AppException(ExceptionEntity.InvalidOTP, "Invalid or expired OTP.");

        var user = _authService.GetUserById(token.UserId)
            ?? throw new AppException(ExceptionEntity.ObjectNotFound, "User not found for verification.");

        var userSubscription = _authService.AddUserSubscription(token.UserId);
        if (userSubscription == null)
        {
            throw new AppException(ExceptionEntity.InternalError, "Failed to create user subscription. Please try again later.");
        }

        user.StatusId = AppStatus.ACTIVE.StatusId;
        user.SubscriptionId = userSubscription.SubscriptionId;
        user.Subscription = userSubscription;
        bool isUpdated = _authService.UpdateUser(user);
        if (!isUpdated)
        {
            throw new AppException(ExceptionEntity.InternalError, "Failed to activate account. Please try again later.");
        }


        var authToken = await IssueNewTokenPair(user, null, null, ipAddress, userAgent, null);
        return new EmailVerificationResponseModel
        {
            AccessToken = authToken.AccessToken,
            RefreshToken = authToken.RefreshToken
        };
    }

    public async Task<AuthTokenResponseModel> Login(LoginRequestModel model, string? ipAddress, string? userAgent)
    {
        var user = _authService.GetActiveUserByEmail(model.EmailId)
            ?? throw new AppException(ExceptionEntity.InvalidCredentials);

        if (!_authService.IsPasswordValid(user, model.Password))
        {
            throw new AppException(ExceptionEntity.InvalidCredentials);
        }

        return await IssueNewTokenPair(user, model.DeviceId, model.DeviceName, ipAddress, userAgent, null);
    }

    public async Task<AuthTokenResponseModel> Refresh(RefreshTokenRequestModel model, string? ipAddress, string? userAgent)
    {
        var tokenResult = await _authService.GetValidRefreshToken(model.RefreshToken)
            ?? throw new AppException(ExceptionEntity.InvalidCredentials, "Invalid, expired or revoked refresh token.");

        var newRefreshToken = GenerateRefreshTokenValue();
        var newRefreshTokenExpiresAt = DateTimeOffset.UtcNow.AddDays(GetRefreshTokenExpiryInDays());

        var rotatedToken = await _authService.RotateRefreshToken(
            tokenResult.refreshToken,
            newRefreshToken,
            newRefreshTokenExpiresAt,
            ipAddress,
            userAgent);

        if (rotatedToken == null)
        {
            throw new AppException(ExceptionEntity.InternalError, "Failed to rotate refresh token.");
        }

        var accessToken = _jwtTokenGenerator.GenerateToken(tokenResult.user);

        return new AuthTokenResponseModel
        {
            AccessToken = accessToken.Token,
            RefreshToken = newRefreshToken,
            AccessTokenExpiresAt = accessToken.ExpiresAt,
            RefreshTokenExpiresAt = newRefreshTokenExpiresAt
        };
    }

    public async Task Logout(LogoutRequestModel model, Guid currentUserGuid)
    {
        if (model.LogoutFromAllDevices)
        {
            await _authService.RevokeAllRefreshTokens(currentUserGuid, "Logout all sessions");
            return;
        }

        if (string.IsNullOrWhiteSpace(model.RefreshToken))
        {
            throw new AppException(ExceptionEntity.InternalError, "Refresh token required for single-session logout.");
        }

        bool revoked = await _authService.RevokeRefreshToken(model.RefreshToken, "Logout", currentUserGuid);
        if (!revoked)
        {
            throw new AppException(ExceptionEntity.InvalidCredentials, "Refresh token is invalid or does not belong to the user.");
        }
    }

    #endregion

    #region Private Methods

    private async Task<AuthTokenResponseModel> IssueNewTokenPair(
        User user,
        string? deviceId,
        string? deviceName,
        string? ipAddress,
        string? userAgent,
        Guid? sessionId)
    {
        var refreshToken = GenerateRefreshTokenValue();
        var refreshTokenExpiresAt = DateTimeOffset.UtcNow.AddDays(GetRefreshTokenExpiryInDays());

        var refreshTokenEntity = await _authService.AddRefreshToken(
            user.UserId,
            refreshToken,
            refreshTokenExpiresAt,
            deviceId,
            deviceName,
            ipAddress,
            userAgent,
            sessionId);

        if (refreshTokenEntity == null)
        {
            throw new AppException(ExceptionEntity.InternalError, "Failed to persist refresh token.");
        }

        var accessToken = _jwtTokenGenerator.GenerateToken(user);
        return new AuthTokenResponseModel
        {
            AccessToken = accessToken.Token,
            RefreshToken = refreshToken,
            AccessTokenExpiresAt = accessToken.ExpiresAt,
            RefreshTokenExpiresAt = refreshTokenExpiresAt
        };
    }

    private int GetRefreshTokenExpiryInDays()
    {
        return int.TryParse(_configuration["Jwt:RefreshTokenExpiresInDays"], out var days) ? days : 14;
    }

    private static string GenerateRefreshTokenValue()
    {
        var randomBytes = RandomNumberGenerator.GetBytes(64);
        return Convert.ToBase64String(randomBytes);
    }

    #endregion
}

