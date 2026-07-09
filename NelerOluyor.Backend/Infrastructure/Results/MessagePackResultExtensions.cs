using MessagePack;

namespace NelerOluyor.Backend.Infrastructure.Results;

public static class MessagePackResultExtensions
{
    public static IResult MessagePack<T>(this IResultExtensions resultExtensions, T data)
    {
        return new MessagePackResult<T>(data);
    }
}

public class MessagePackResult<T>(T data) : IResult
{
    public async Task ExecuteAsync(HttpContext httpContext)
    {
        httpContext.Response.ContentType = "application/x-msgpack";
        await MessagePackSerializer.SerializeAsync(httpContext.Response.Body, data);
    }
}
