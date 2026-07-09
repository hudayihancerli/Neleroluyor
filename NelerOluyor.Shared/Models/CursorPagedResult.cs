using System.Collections.Generic;

namespace NelerOluyor.Shared.Models;

public class CursorPagedResult<T>
{
    public IEnumerable<T> Data { get; set; } = new List<T>();
    public string? NextCursor { get; set; }
    public bool HasNextPage { get; set; }
}
