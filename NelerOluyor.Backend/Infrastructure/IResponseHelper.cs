namespace NelerOluyor.Backend.Infrastructure;

public interface IResponseHelper
{
    IResult Ok<T>(T? value, string message = "OK", string? redirectUrl = null);
    IResult Created<T>(T? value, string message = "Created", string? redirectUrl = null);
    IResult Accepted<T>(T? value, string message = "Accepted", string? redirectUrl = null);
    IResult NoContent(string message = "No Content");

    IResult BadRequest(string message = "Bad Request");
    IResult Unauthorized(string message = "Unauthorized");
    IResult PaymentRequired(string message = "Payment Required");
    IResult Forbidden(string message = "Forbidden");
    IResult NotFound(string message = "Not Found");
    IResult MethodNotAllowed(string message = "Method Not Allowed");
    IResult NotAcceptable(string message = "Not Acceptable");
    IResult RequestTimeout(string message = "Request Timeout");
    IResult Conflict(string message = "Conflict");
    IResult Gone(string message = "Gone");
    IResult UnsupportedMediaType(string message = "Unsupported Media Type");
    IResult UnprocessableEntity(string message = "Unprocessable Entity");
    IResult TooManyRequests(string message = "Too Many Requests");

    IResult InternalServerError(string message = "Internal Server Error");
    IResult NotImplemented(string message = "Not Implemented");
    IResult BadGateway(string message = "Bad Gateway");
    IResult ServiceUnavailable(string message = "Service Unavailable");
    IResult GatewayTimeout(string message = "Gateway Timeout");

    IResult Success<T>(T? value, string message = "Success", int statusCode = 200, string? redirectUrl = null);
    IResult Error(string message, int statusCode = 400, string? traceId = null, List<string>? errors = null);
}
