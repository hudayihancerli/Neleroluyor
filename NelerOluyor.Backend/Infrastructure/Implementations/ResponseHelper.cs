using NelerOluyor.Shared.DTOs;

namespace NelerOluyor.Backend.Infrastructure.Implementations;

public class ResponseHelper : IResponseHelper
{
    // --- 2xx Success ---

    public IResult Ok<T>(T? value, string message = "OK", string? redirectUrl = null)
    {
        return Microsoft.AspNetCore.Http.Results.Json(ApiResponse<T>.Success(value!, message, 200, redirectUrl), statusCode: 200);
    }

    public IResult Created<T>(T? value, string message = "Created", string? redirectUrl = null)
    {
        return Microsoft.AspNetCore.Http.Results.Json(ApiResponse<T>.Success(value!, message, 201, redirectUrl), statusCode: 201);
    }

    public IResult Accepted<T>(T? value, string message = "Accepted", string? redirectUrl = null)
    {
        return Microsoft.AspNetCore.Http.Results.Json(ApiResponse<T>.Success(value!, message, 202, redirectUrl), statusCode: 202);
    }

    public IResult NoContent(string message = "No Content")
    {
        return Microsoft.AspNetCore.Http.Results.Json(ApiResponse<object>.Success(null!, message, 204), statusCode: 204);
    }

    // --- 4xx Client Errors ---

    public IResult BadRequest(string message = "Bad Request")
    {
        return Microsoft.AspNetCore.Http.Results.Json(ApiResponse<object>.Error(message), statusCode: 400);
    }

    public IResult Unauthorized(string message = "Unauthorized")
    {
        return Microsoft.AspNetCore.Http.Results.Json(ApiResponse<object>.Error(message, 401), statusCode: 401);
    }

    public IResult PaymentRequired(string message = "Payment Required")
    {
        return Microsoft.AspNetCore.Http.Results.Json(ApiResponse<object>.Error(message, 402), statusCode: 402);
    }

    public IResult Forbidden(string message = "Forbidden")
    {
        return Microsoft.AspNetCore.Http.Results.Json(ApiResponse<object>.Error(message, 403), statusCode: 403);
    }

    public IResult NotFound(string message = "Not Found")
    {
        return Microsoft.AspNetCore.Http.Results.Json(ApiResponse<object>.Error(message, 404), statusCode: 404);
    }

    public IResult MethodNotAllowed(string message = "Method Not Allowed")
    {
        return Microsoft.AspNetCore.Http.Results.Json(ApiResponse<object>.Error(message, 405), statusCode: 405);
    }

    public IResult NotAcceptable(string message = "Not Acceptable")
    {
        return Microsoft.AspNetCore.Http.Results.Json(ApiResponse<object>.Error(message, 406), statusCode: 406);
    }

    public IResult RequestTimeout(string message = "Request Timeout")
    {
        return Microsoft.AspNetCore.Http.Results.Json(ApiResponse<object>.Error(message, 408), statusCode: 408);
    }

    public IResult Conflict(string message = "Conflict")
    {
        return Microsoft.AspNetCore.Http.Results.Json(ApiResponse<object>.Error(message, 409), statusCode: 409);
    }

    public IResult Gone(string message = "Gone")
    {
        return Microsoft.AspNetCore.Http.Results.Json(ApiResponse<object>.Error(message, 410), statusCode: 410);
    }

    public IResult UnsupportedMediaType(string message = "Unsupported Media Type")
    {
        return Microsoft.AspNetCore.Http.Results.Json(ApiResponse<object>.Error(message, 415), statusCode: 415);
    }

    public IResult UnprocessableEntity(string message = "Unprocessable Entity")
    {
        return Microsoft.AspNetCore.Http.Results.Json(ApiResponse<object>.Error(message, 422), statusCode: 422);
    }

    public IResult TooManyRequests(string message = "Too Many Requests")
    {
        return Microsoft.AspNetCore.Http.Results.Json(ApiResponse<object>.Error(message, 429), statusCode: 429);
    }

    // --- 5xx Server Errors ---

    public IResult InternalServerError(string message = "Internal Server Error")
    {
        return Microsoft.AspNetCore.Http.Results.Json(ApiResponse<object>.Error(message, 500), statusCode: 500);
    }

    public IResult NotImplemented(string message = "Not Implemented")
    {
        return Microsoft.AspNetCore.Http.Results.Json(ApiResponse<object>.Error(message, 501), statusCode: 501);
    }

    public IResult BadGateway(string message = "Bad Gateway")
    {
        return Microsoft.AspNetCore.Http.Results.Json(ApiResponse<object>.Error(message, 502), statusCode: 502);
    }

    public IResult ServiceUnavailable(string message = "Service Unavailable")
    {
        return Microsoft.AspNetCore.Http.Results.Json(ApiResponse<object>.Error(message, 503), statusCode: 503);
    }

    public IResult GatewayTimeout(string message = "Gateway Timeout")
    {
        return Microsoft.AspNetCore.Http.Results.Json(ApiResponse<object>.Error(message, 504), statusCode: 504);
    }
    
    // --- Custom / Generic (for dynamic status codes) ---
    
    public IResult Success<T>(T? value, string message = "Success", int statusCode = 200, string? redirectUrl = null)
    {
        return Microsoft.AspNetCore.Http.Results.Json(ApiResponse<T>.Success(value!, message, statusCode, redirectUrl), statusCode: statusCode);
    }

    public IResult Error(string message, int statusCode = 400, string? traceId = null, System.Collections.Generic.List<string>? errors = null)
    {
        return Microsoft.AspNetCore.Http.Results.Json(ApiResponse<object>.Error(message, statusCode, traceId, errors), statusCode: statusCode);
    }
}
