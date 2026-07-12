namespace NelerOluyor.Shared.Models;

public class HypermediaWrapper<T>(T data)
{
    public T Data { get; set; } = data;
    public List<LinkResource> Links { get; set; } = [];
}
