using System.Collections.Generic;

namespace NelerOluyor.Shared.Models;

public class HypermediaWrapper<T>
{
    public T Data { get; set; }
    public List<LinkResource> Links { get; set; } = new List<LinkResource>();

    public HypermediaWrapper(T data)
    {
        Data = data;
    }
}
