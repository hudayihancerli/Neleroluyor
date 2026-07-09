using NelerOluyor.Shared.DTOs;

namespace NelerOluyor.Backend.Infrastructure;

public class ResponseHelper : IResponseHelper
{
    // --- 2xx Success ---

    public IResult Ok<T>(T? value, string message = "OK")
    {
        return Results.Json(ApiResponse<T>.Success(value!, message), statusCode: 200);
    }

    public IResult Created<T>(T? value, string message = "Created")
    {
        return Results.Json(ApiResponse<T>.Success(value!, message, 201), statusCode: 201);
    }

    public IResult Accepted<T>(T? value, string message = "Accepted")
    {
        return Results.Json(ApiResponse<T>.Success(value!, message, 202), statusCode: 202);
    }

    public IResult NoContent(string message = "No Content")
    {
        return Results.Json(ApiResponse<object>.Success(null!, message, 204), statusCode: 204);
    }

    // --- 4xx Client Errors ---

    public IResult BadRequest(string message = "Bad Request")
    {
        return Results.Json(ApiResponse<object>.Error(message), statusCode: 400);
    }

    public IResult Unauthorized(string message = "Unauthorized")
    {
        return Results.Json(ApiResponse<object>.Error(message, 401), statusCode: 401);
    }

    public IResult PaymentRequired(string message = "Payment Required")
    {
        return Results.Json(ApiResponse<object>.Error(message, 402), statusCode: 402);
    }

    public IResult Forbidden(string message = "Forbidden")
    {
        return Results.Json(ApiResponse<object>.Error(message, 403), statusCode: 403);
    }

    public IResult NotFound(string message = "Not Found")
    {
        return Results.Json(ApiResponse<object>.Error(message, 404), statusCode: 404);
    }

    public IResult MethodNotAllowed(string message = "Method Not Allowed")
    {
        return Results.Json(ApiResponse<object>.Error(message, 405), statusCode: 405);
    }

    public IResult NotAcceptable(string message = "Not Acceptable")
    {
        return Results.Json(ApiResponse<object>.Error(message, 406), statusCode: 406);
    }

    public IResult RequestTimeout(string message = "Request Timeout")
    {
        return Results.Json(ApiResponse<object>.Error(message, 408), statusCode: 408);
    }

    public IResult Conflict(string message = "Conflict")
    {
        return Results.Json(ApiResponse<object>.Error(message, 409), statusCode: 409);
    }

    public IResult Gone(string message = "Gone")
    {
        return Results.Json(ApiResponse<object>.Error(message, 410), statusCode: 410);
    }

    public IResult UnsupportedMediaType(string message = "Unsupported Media Type")
    {
        return Results.Json(ApiResponse<object>.Error(message, 415), statusCode: 415);
    }

    public IResult UnprocessableEntity(string message = "Unprocessable Entity")
    {
        return Results.Json(ApiResponse<object>.Error(message, 422), statusCode: 422);
    }

    public IResult TooManyRequests(string message = "Too Many Requests")
    {
        return Results.Json(ApiResponse<object>.Error(message, 429), statusCode: 429);
    }

    // --- 5xx Server Errors ---

    public IResult InternalServerError(string message = "Internal Server Error")
    {
        return Results.Json(ApiResponse<object>.Error(message, 500), statusCode: 500);
    }

    public IResult NotImplemented(string message = "Not Implemented")
    {
        return Results.Json(ApiResponse<object>.Error(message, 501), statusCode: 501);
    }

    public IResult BadGateway(string message = "Bad Gateway")
    {
        return Results.Json(ApiResponse<object>.Error(message, 502), statusCode: 502);
    }

    public IResult ServiceUnavailable(string message = "Service Unavailable")
    {
        return Results.Json(ApiResponse<object>.Error(message, 503), statusCode: 503);
    }

    public IResult GatewayTimeout(string message = "Gateway Timeout")
    {
        return Results.Json(ApiResponse<object>.Error(message, 504), statusCode: 504);
    }
    
    // --- Custom / Generic (for dynamic status codes) ---
    
    public IResult Success<T>(T? value, string message = "Success", int statusCode = 200)
    {
        return Results.Json(ApiResponse<T>.Success(value!, message, statusCode), statusCode: statusCode);
    }

    public IResult Error(string message, int statusCode = 400)
    {
        return Results.Json(ApiResponse<object>.Error(message, statusCode), statusCode: statusCode);
    }
}
