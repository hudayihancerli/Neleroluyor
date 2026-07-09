using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using NelerOluyor.Backend.Infrastructure.Exceptions;
using NelerOluyor.Backend.Infrastructure;
using System.Linq;

namespace NelerOluyor.Backend.Middlewares;

public sealed class GlobalExceptionHandler(
    ILogger<GlobalExceptionHandler> logger,
    IResponseHelper responseHelper,
    IHostEnvironment env)
    : IExceptionHandler
{
    public async ValueTask<bool> TryHandleAsync(
        HttpContext httpContext, 
        Exception exception, 
        CancellationToken cancellationToken)
    {
        var statusCode = exception switch
        {
            AppException appEx => (int)appEx.StatusCode,
            UnauthorizedAccessException => StatusCodes.Status403Forbidden,
            ArgumentException or ArgumentNullException or ArgumentOutOfRangeException => StatusCodes.Status400BadRequest,
            KeyNotFoundException => StatusCodes.Status404NotFound,
            NotImplementedException => StatusCodes.Status501NotImplemented,
            TimeoutException or TaskCanceledException or OperationCanceledException => StatusCodes.Status408RequestTimeout,
            FluentValidation.ValidationException => StatusCodes.Status400BadRequest,
            Microsoft.EntityFrameworkCore.DbUpdateConcurrencyException => StatusCodes.Status409Conflict,
            _ => StatusCodes.Status500InternalServerError
        };

        if (statusCode >= 500)
        {
            logger.LogError(exception, "Unhandled system exception! TraceId: {TraceId}", httpContext.TraceIdentifier);
        }
        else
        {
            logger.LogWarning("Business warning ({StatusCode}): {Message}. TraceId: {TraceId}", 
                statusCode, exception.Message, httpContext.TraceIdentifier);
        }

        var detail = env.IsDevelopment() ? exception.Message : GetSafeErrorMessage(exception);
        
        // Eğer hata FluentValidation'dan geliyorsa liste olarak çıkart
        System.Collections.Generic.List<string>? errors = null;
        if (exception is FluentValidation.ValidationException validationException)
        {
            errors = validationException.Errors.Select(e => e.ErrorMessage).ToList();
        }

        // Proje geneli standart ApiResponse formatına geçiş
        var errorResult = responseHelper.Error(
            message: detail, 
            statusCode: statusCode, 
            traceId: httpContext.TraceIdentifier,
            errors: errors
        );

        await errorResult.ExecuteAsync(httpContext);
        
        return true;
    }

    private static string GetSafeErrorMessage(Exception exception)
    {
        return exception is AppException ? exception.Message : "An unexpected fault happened. Try again later.";
    }
}
