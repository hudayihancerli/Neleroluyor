namespace NelerOluyor.Shared.DTOs;

public class ApiResult
{
    public bool IsSuccess { get; set; }
    public int StatusCode { get; set; }
    public string Message { get; set; } = string.Empty;
    public string? TraceId { get; set; }
    public List<string>? Errors { get; set; }
    public string? RedirectUrl { get; set; }
}

public class ApiResponse<T>
{
    public T? Value { get; set; }
    public ApiResult Result { get; set; } = new();

    public static ApiResponse<T> Success(T value, string message = "Success", int statusCode = 200, string? redirectUrl = null)
    {
        return new ApiResponse<T>
        {
            Value = value,
            Result = new ApiResult
            {
                IsSuccess = true,
                StatusCode = statusCode,
                Message = message,
                RedirectUrl = redirectUrl
            }
        };
    }

    public static ApiResponse<T> Error(string message, int statusCode = 400, string? traceId = null, List<string>? errors = null)
    {
        return new ApiResponse<T>
        {
            Value = default,
            Result = new ApiResult
            {
                IsSuccess = false,
                StatusCode = statusCode,
                Message = message,
                TraceId = traceId,
                Errors = errors
            }
        };
    }
}
