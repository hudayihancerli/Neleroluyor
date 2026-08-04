using Microsoft.Extensions.Caching.Distributed;
using System.Text.Json;

namespace NelerOluyor.Backend.Middlewares.Filters;

public class RedisIdempotencyFilter(IDistributedCache cache) : IEndpointFilter
{
    private readonly IDistributedCache _cache = cache ?? throw new ArgumentNullException(nameof(cache));
    private const string HeaderName = "Idempotency-Key";
    private const int InFlightLockExpirationMinutes = 2;
    private const int SuccessResponseCacheExpirationHours = 24;

    public async ValueTask<object?> InvokeAsync(EndpointFilterInvocationContext context, EndpointFilterDelegate next)
    {
        var request = context.HttpContext.Request;

        var env = context.HttpContext.RequestServices.GetService<Microsoft.AspNetCore.Hosting.IWebHostEnvironment>();
        if (env != null && env.IsEnvironment("Testing"))
        {
            return await next(context);
        }

        if (!request.Headers.TryGetValue(HeaderName, out var keyValues) || string.IsNullOrWhiteSpace(keyValues.ToString()))
        {
            return Results.Problem("Idempotency-Key header is missing.", statusCode: StatusCodes.Status400BadRequest);
        }

        var idempotencyKey = $"idemp:{keyValues}";

       
        var cachedResponse = await _cache.GetStringAsync(idempotencyKey);
        
        if (!string.IsNullOrEmpty(cachedResponse))
        {
            return cachedResponse switch
            {
                "processing" => Results.Problem("A request with the same Idempotency-Key is currently being processed.",
                    statusCode: StatusCodes.Status409Conflict),
                "{}" => Results.NoContent(),
                _ => Results.Content(cachedResponse, "application/json")
            };
        }

        await _cache.SetStringAsync(idempotencyKey, "processing", new DistributedCacheEntryOptions 
        { 
            AbsoluteExpirationRelativeToNow = TimeSpan.FromMinutes(InFlightLockExpirationMinutes)
        });

        var result = await next(context);
        if (result is IStatusCodeHttpResult { StatusCode: >= 200 and < 300 })
        {
            var serializedResult = "{}";
            if (result is IValueHttpResult { Value: not null } valueResult)
            {
                serializedResult = JsonSerializer.Serialize(valueResult.Value);
            }
            
            var cacheOptions = new DistributedCacheEntryOptions
            {
                AbsoluteExpirationRelativeToNow = TimeSpan.FromHours(SuccessResponseCacheExpirationHours) 
            };
            await _cache.SetStringAsync(idempotencyKey, serializedResult, cacheOptions);
        }
        else
        {
            await _cache.RemoveAsync(idempotencyKey);
        }

        return result;
    }
}
