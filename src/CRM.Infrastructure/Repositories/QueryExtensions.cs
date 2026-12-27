using CRM.Application.Common;
using Microsoft.EntityFrameworkCore;

namespace CRM.Infrastructure.Repositories;

internal static class QueryExtensions
{
    public static async Task<PagedResult<T>> ToPagedAsync<T>(
        this IQueryable<T> source, PageQuery query, CancellationToken ct)
    {
        var total = await source.CountAsync(ct);
        var items = await source.Skip((query.Page - 1) * query.PageSize).Take(query.PageSize).ToListAsync(ct);
        return new PagedResult<T>(items, total, query.Page, query.PageSize);
    }
}
