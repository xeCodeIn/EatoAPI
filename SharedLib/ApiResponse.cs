namespace Eato.Api.SharedLib
{
    
    public class ApiResponse<T>(T? data, string? message = null)
    {
        public bool IsSuccess { get; set; } = true;
        public string? Message { get; set; } = message;
        public T? Data { get; set; } = data;
        public ApiError? Error { get; set; }

    }

    public class ApiError
    {
        public required string ErrorCode {get; set;}
        public string? Message { get; set; } 
    }

}