

using Eato.Api.ExceptionEntities;

namespace Eato.Api.AppException;
public class AppException(ExceptionModel exceptionModel, string? AdditionalMessage = null) : Exception(AdditionalMessage ?? exceptionModel?.Message)
{
    public string ErrorCode { get; } = exceptionModel?.ErrorCode ?? "INTERNAL_SERVER_ERROR";
}