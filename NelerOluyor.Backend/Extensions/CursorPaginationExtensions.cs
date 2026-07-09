using System;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using NelerOluyor.Shared.Models;

namespace NelerOluyor.Backend.Extensions;

public static class CursorPaginationExtensions
{
    // A simplified example assuming entities have a Guid Id which can be converted to a string cursor.
    // In production, cursors are typically base64 encoded strings of sequential IDs or Timestamps.
    public static async Task<CursorPagedResult<T>> ToCursorPagedResultAsync<T>(
        this IQueryable<T> query,
        int take,
        Func<T, string> cursorSelector) where T : class
    {
        // Fetch 1 more than requested to check if there is a next page
        var items = await query.Take(take + 1).ToListAsync();
        
        var hasNextPage = items.Count > take;
        if (hasNextPage)
        {
            items.RemoveAt(items.Count - 1);
        }
        
        var nextCursor = hasNextPage ? cursorSelector(items.Last()) : null;

        return new CursorPagedResult<T>
        {
            Data = items,
            HasNextPage = hasNextPage,
            NextCursor = nextCursor
        };
    }
}
