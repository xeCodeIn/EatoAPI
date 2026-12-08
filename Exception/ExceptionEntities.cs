namespace Eato.Api.ExceptionEntities;

public static class ExceptionEntity
{
    public static readonly ExceptionModel EmailAlreadyExist = new("EMAIL_ALREADY_EXIST", "The email address is already registered.");
    public static readonly ExceptionModel InvalidCredentials = new("INVALID_CREDENTIALS", "Oops! Invalid credentials.");
    public static readonly ExceptionModel ObjectNotFound = new("OBJECT_NOT_FOUND", "The requested object was not found.");
    public static readonly ExceptionModel InvalidOTP = new("INVALID_OTP", "The provided OTP is invalid or has expired.");
    public static readonly ExceptionModel InternalError = new("INTERNAL_ERROR", "An internal server error occurred.");
    public static readonly ExceptionModel InvalidRequest = new("INVALID_REQUEST", "The request is invalid.");
    public static readonly ExceptionModel ExternalServiceError = new("EXTERNAL_SERVICE_ERROR", "The external service request failed.");
}

public sealed record ExceptionModel(string ErrorCode, string? Message);