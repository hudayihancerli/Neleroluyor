using System;
using System.Net;

namespace NelerOluyor.Backend.Infrastructure.Exceptions;

public class AppException(string message, HttpStatusCode statusCode = HttpStatusCode.InternalServerError)
    : Exception(message)
{
    public HttpStatusCode StatusCode { get; } = statusCode;
}
