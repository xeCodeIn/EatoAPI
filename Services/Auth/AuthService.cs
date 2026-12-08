namespace Eato.Api.Services.Auth;
using Microsoft.EntityFrameworkCore;
using Eato.Api.DataContexts.DataModels.User;
using Eato.Api.Utilities;
using System.Security.Cryptography;
using System.Threading.Tasks;

public interface IAuthService
{
    bool EmailExists(string emailId);
    User? AddUser(User user);
    UserSubscription? AddUserSubscription(int userId);
    User? GetUserById(int userId);
    User? GetActiveUserByEmail(string emailId);
    bool IsPasswordValid(User user, string plainPassword);
    string GenerateOTP();
    Task<EmailVerificationToken?> AddEmailVerificationToken(int userId, string hashedOtp, int expirationMinutes = 30);
    EmailVerificationToken? GetEmailVerificationToken(Guid userId);
    EmailVerificationToken? VerifyOTP(Guid verificationToken, string otp);
    bool UpdateUser(User user);
    Task<UserRefreshToken?> AddRefreshToken(
        int userId,
        string plainRefreshToken,
        DateTimeOffset expiresAt,
        string? deviceId,
        string? deviceName,
        string? ipAddress,
        string? userAgent,
        Guid? sessionId = null);
    Task<(User user, UserRefreshToken refreshToken)?> GetValidRefreshToken(string plainRefreshToken);
    Task<UserRefreshToken?> RotateRefreshToken(
        UserRefreshToken currentToken,
        string newPlainRefreshToken,
        DateTimeOffset expiresAt,
        string? ipAddress,
        string? userAgent);
    Task<bool> RevokeRefreshToken(string plainRefreshToken, string reason, Guid? expectedUserGuid = null);
    Task<int> RevokeAllRefreshTokens(Guid userGuid, string reason);
}

public class AuthService : IAuthService
{
    private readonly AppDataContext _appDataContext;

    private readonly ICryptography _cryptography;

    public AuthService(AppDataContext appDataContext, ICryptography cryptography)
    {
        _appDataContext = appDataContext;
        _cryptography = cryptography;
    }

    public bool EmailExists(string emailId)
    {
        return _appDataContext.Users.AsNoTracking().Any(u => u.EmailId.ToLower() == emailId.ToLower() && u.StatusId == AppStatus.ACTIVE.StatusId);
    }

    public User? GetUserById(int userId)
    {
        return _appDataContext.Users
            .Include(u => u.Subscription)
            .FirstOrDefault(u => u.UserId == userId);
    }

    public User? GetActiveUserByEmail(string emailId)
    {
        return _appDataContext.Users
            .Include(u => u.Subscription)
            .FirstOrDefault(u =>
                u.EmailId.ToLower() == emailId.ToLower() &&
                u.StatusId == AppStatus.ACTIVE.StatusId);
    }

    public bool IsPasswordValid(User user, string plainPassword)
    {
        var passwordHash = _cryptography.HashValue(plainPassword);
        return string.Equals(user.PasswordHash, passwordHash, StringComparison.Ordinal);
    }

    public User? AddUser(User user)
    {
        try
        {
            _appDataContext.Users.Add(user);
            _appDataContext.SaveChanges();
            return user;
        }
        catch (Exception ex )
        {
            Console.WriteLine($"Error adding user: {ex.Message}");
            return null;
        }
    }

    public UserSubscription? AddUserSubscription(int userId)
    {
        try
        {
            var userSubscription = new UserSubscription
            {
                PlanCode = "PREMIUM",
                StatusId = AppStatus.ACTIVE.StatusId,
                StartDate = DateTime.UtcNow,
                AutoRenew = true
            };

            _appDataContext.Add(userSubscription);
            _appDataContext.SaveChanges();
            return userSubscription;
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error adding subscription: {ex.Message}");
            return null;
        }
    }

    public string GenerateOTP()
    {
        byte[] tokenData = new byte[6];
        RandomNumberGenerator.Fill(tokenData);
        int otp = (Math.Abs(BitConverter.ToInt32(tokenData, 0)) % 900000) + 100000;
        return otp.ToString();
    }

    public async Task<EmailVerificationToken?> AddEmailVerificationToken(int userId, string hashedOtp, int expirationMinutes = 5)
    {
        try
        {
            await _appDataContext.EmailVerificationTokens
                                 .Where( t => t.UserId == userId && !t.IsUsed)
                                 .ExecuteDeleteAsync();

            var emailToken = new EmailVerificationToken
            {
                UserId = userId,
                HashedCode = hashedOtp,
                ExpiresAt = DateTimeOffset.UtcNow.AddMinutes(expirationMinutes),
                IsUsed = false
            };

            _appDataContext.EmailVerificationTokens.Add(emailToken);
            _appDataContext.SaveChanges();
            return emailToken;
        }
        catch (Exception)
        {
            return null;
        }
    }

    public EmailVerificationToken? GetEmailVerificationToken(Guid userId)
    {
        return _appDataContext?.EmailVerificationTokens?
            .AsNoTracking()?
            .FirstOrDefault(t => t.User.UserGuid == userId && !t.IsUsed);
    }

    public EmailVerificationToken? VerifyOTP(Guid emailVerificationTokenGuid, string otp)
    {
        try
        {
            var token = _appDataContext.EmailVerificationTokens
                .FirstOrDefault(t => t.EmailVerificationTokenGuid == emailVerificationTokenGuid && !t.IsUsed);

            if (token == null)
                return null;

            if (token.ExpiresAt < DateTimeOffset.UtcNow)
                return null;

            string hashedOtp = _cryptography.HashValue(otp);
            if (token.HashedCode != hashedOtp)
                return null;

            token.IsUsed = true;
            _appDataContext.SaveChanges();

            return token;
        }
        catch (Exception)
        {
            return null;
        }
    }

    public bool UpdateUser(User user)
    {
        try
        {
            _appDataContext.Users.Update(user);
            _appDataContext.SaveChanges();
            return true;
        }
        catch (Exception)
        {
            return false;
        }
    }

    public async Task<UserRefreshToken?> AddRefreshToken(
        int userId,
        string plainRefreshToken,
        DateTimeOffset expiresAt,
        string? deviceId,
        string? deviceName,
        string? ipAddress,
        string? userAgent,
        Guid? sessionId = null)
    {
        try
        {
            var tokenEntity = new UserRefreshToken
            {
                UserId = userId,
                TokenHash = _cryptography.HashValue(plainRefreshToken),
                SessionId = sessionId ?? Guid.NewGuid(),
                DeviceId = deviceId,
                DeviceName = deviceName,
                CreatedByIp = ipAddress,
                UserAgent = userAgent,
                ExpiresAt = expiresAt,
                LastUsedAt = DateTimeOffset.UtcNow
            };

            _appDataContext.UserRefreshTokens.Add(tokenEntity);
            await _appDataContext.SaveChangesAsync();
            return tokenEntity;
        }
        catch (Exception)
        {
            return null;
        }
    }

    public async Task<(User user, UserRefreshToken refreshToken)?> GetValidRefreshToken(string plainRefreshToken)
    {
        var tokenHash = _cryptography.HashValue(plainRefreshToken);

        var refreshToken = await _appDataContext.UserRefreshTokens
            .Include(rt => rt.User)
                .ThenInclude(u => u.Subscription)
            .FirstOrDefaultAsync(rt => rt.TokenHash == tokenHash);

        if (refreshToken == null)
        {
            return null;
        }

        if (refreshToken.RevokedAt.HasValue || refreshToken.ExpiresAt <= DateTimeOffset.UtcNow)
        {
            return null;
        }

        if (refreshToken.User.StatusId != AppStatus.ACTIVE.StatusId)
        {
            return null;
        }

        return (refreshToken.User, refreshToken);
    }

    public async Task<UserRefreshToken?> RotateRefreshToken(
        UserRefreshToken currentToken,
        string newPlainRefreshToken,
        DateTimeOffset expiresAt,
        string? ipAddress,
        string? userAgent)
    {
        try
        {
            var rotatedToken = new UserRefreshToken
            {
                UserId = currentToken.UserId,
                TokenHash = _cryptography.HashValue(newPlainRefreshToken),
                SessionId = currentToken.SessionId,
                DeviceId = currentToken.DeviceId,
                DeviceName = currentToken.DeviceName,
                CreatedByIp = ipAddress ?? currentToken.CreatedByIp,
                UserAgent = userAgent ?? currentToken.UserAgent,
                ExpiresAt = expiresAt,
                LastUsedAt = DateTimeOffset.UtcNow
            };

            currentToken.RevokedAt = DateTimeOffset.UtcNow;
            currentToken.RevokedReason = "Rotated";
            currentToken.ReplacedByTokenGuid = rotatedToken.UserRefreshTokenGuid;
            currentToken.LastUsedAt = DateTimeOffset.UtcNow;

            _appDataContext.UserRefreshTokens.Add(rotatedToken);
            await _appDataContext.SaveChangesAsync();

            return rotatedToken;
        }
        catch (Exception)
        {
            return null;
        }
    }

    public async Task<bool> RevokeRefreshToken(string plainRefreshToken, string reason, Guid? expectedUserGuid = null)
    {
        var tokenHash = _cryptography.HashValue(plainRefreshToken);

        var refreshToken = await _appDataContext.UserRefreshTokens
            .Include(rt => rt.User)
            .FirstOrDefaultAsync(rt => rt.TokenHash == tokenHash);

        if (refreshToken == null)
        {
            return false;
        }

        if (expectedUserGuid.HasValue && refreshToken.User.UserGuid != expectedUserGuid.Value)
        {
            return false;
        }

        if (refreshToken.RevokedAt.HasValue)
        {
            return true;
        }

        refreshToken.RevokedAt = DateTimeOffset.UtcNow;
        refreshToken.RevokedReason = reason;
        refreshToken.LastUsedAt = DateTimeOffset.UtcNow;
        await _appDataContext.SaveChangesAsync();
        return true;
    }

    public async Task<int> RevokeAllRefreshTokens(Guid userGuid, string reason)
    {
        var activeTokens = await _appDataContext.UserRefreshTokens
            .Include(rt => rt.User)
            .Where(rt => rt.User.UserGuid == userGuid && !rt.RevokedAt.HasValue && rt.ExpiresAt > DateTimeOffset.UtcNow)
            .ToListAsync();

        if (!activeTokens.Any())
        {
            return 0;
        }

        var revokedAt = DateTimeOffset.UtcNow;
        foreach (var token in activeTokens)
        {
            token.RevokedAt = revokedAt;
            token.RevokedReason = reason;
            token.LastUsedAt = revokedAt;
        }

        await _appDataContext.SaveChangesAsync();
        return activeTokens.Count;
    }
}

