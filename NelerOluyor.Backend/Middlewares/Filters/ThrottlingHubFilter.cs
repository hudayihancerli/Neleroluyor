using System.Collections.Concurrent;
using Microsoft.AspNetCore.SignalR;

namespace NelerOluyor.Backend.Middlewares.Filters;

public class ThrottlingHubFilter(ILogger<ThrottlingHubFilter> logger) : IHubFilter
{
    private readonly ConcurrentDictionary<string, (int Count, long WindowStart)> _connectionStats = new();
    
    private const int MaxRequestsPerSecond = 10;
    private const long WindowSizeMilliseconds = 1000; 

    public async ValueTask<object?> InvokeMethodAsync(
        HubInvocationContext invocationContext, 
        Func<HubInvocationContext, ValueTask<object?>> next)
    {
        var connectionId = invocationContext.Context.ConnectionId;
        
        var nowTicks = Environment.TickCount64;

    
        var stats = _connectionStats.AddOrUpdate(
            key: connectionId,
            addValueFactory: static (_, ticks) => (1, ticks),
            updateValueFactory: static (_, current, ticks) => ticks - current.WindowStart > WindowSizeMilliseconds 
                ? (1, ticks) 
                : (current.Count + 1, current.WindowStart),
            factoryArgument: nowTicks);

        if (stats.Count <= MaxRequestsPerSecond) return await next(invocationContext);
        logger.LogWarning("Connection {ConnectionId} exceeded rate limit. Aborting connection.", connectionId);
        invocationContext.Context.Abort();
        return null;

    }

    public Task OnDisconnectedAsync(HubLifetimeContext context, Exception? exception, Func<HubLifetimeContext, Exception?, Task> next)
    {
        _connectionStats.TryRemove(context.Context.ConnectionId, out _);
        return next(context, exception);
    }
}
