namespace CommerceShop.Infrastructure
{
    public static class QueryableExtensions
    {
        // لازم الـ query يكون معمول له OrderBy قبل ما تنادي الدالة
        public static async Task<PagedResult<T>> ToPagedResultAsync<T>(
            this IQueryable<T> query,
            int pageNumber,
            int pageSize,
            CancellationToken ct = default)
        {
            pageNumber = pageNumber < 1 ? 1 : pageNumber;
            pageSize = pageSize is < 1 or > 500 ? 10 : pageSize;

            var totalCount = await query.CountAsync(ct);
            var items = await query
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync(ct);

            return new PagedResult<T>
            {
                Items = items,
                PageNumber = pageNumber,
                PageSize = pageSize,
                TotalCount = totalCount,
                TotalPages = (int)Math.Ceiling(totalCount / (double)pageSize)
            };
        }

        public static Task<PagedResult<T>> ToPagedResultAsync<T>(
            this IQueryable<T> query, PaginationQuery page, CancellationToken ct = default)
            => query.ToPagedResultAsync(page.PageNumber, page.PageSize, ct);
    }
}
