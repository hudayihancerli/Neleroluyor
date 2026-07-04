namespace NelerOluyor.Shared.DTOs;

public class ApiResult
{
    public bool IsSuccess { get; set; }
    public int StatusCode { get; set; }
    public string Message { get; set; } = string.Empty;
}

public class ApiResponse<T>
{
    public T? Value { get; set; }
    public ApiResult Result { get; set; } = new();

    public static ApiResponse<T> Success(T value, string message = "Success", int statusCode = 200)
    {
        return new ApiResponse<T>
        {
            Value = value,
            Result = new ApiResult
            {
                IsSuccess = true,
                StatusCode = statusCode,
                Message = message
            }
        };
    }

    public static ApiResponse<T> Error(string message, int statusCode = 400)
    {
        return new ApiResponse<T>
        {
            Value = default,
            Result = new ApiResult
            {
                IsSuccess = false,
                StatusCode = statusCode,
                Message = message
            }
        };
    }
}
