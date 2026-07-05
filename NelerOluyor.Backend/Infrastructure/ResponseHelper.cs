using Microsoft.AspNetCore.Http;
using NelerOluyor.Shared.DTOs;

namespace NelerOluyor.Backend.Infrastructure;

public static class ResponseHelper
{
    public static IResult Ok<T>(T? value, string message = "Success", int statusCode = 200)
    {
        var response = ApiResponse<T>.Success(value!, message, statusCode);
        return Results.Json(response, statusCode: statusCode);
    }

    public static IResult Error(string message, int statusCode = 400)
    {
        var response = ApiResponse<object>.Error(message, statusCode);
        return Results.Json(response, statusCode: statusCode);
    }
}
