namespace CommerceShop.Application.Common
{
    public static class Pagination
    {
        public const int DefaultPageNumber = 1;
        public const int DefaultPageSize = 10;
        public const int MaxPageSize = 500;

        public static int NormalizePageNumber(int pageNumber)
            => pageNumber < 1 ? DefaultPageNumber : pageNumber;

        public static int NormalizePageSize(int pageSize)
        {
            if (pageSize < 1)
                return DefaultPageSize;

            if (pageSize > MaxPageSize)
                return MaxPageSize;

            return pageSize;
        }

        public static PagedResult<TDestination> Map<TSource, TDestination>(
            this PagedResult<TSource> source,
            Func<TSource, TDestination> selector)
        {
            return new PagedResult<TDestination>
            {
                Items = source.Items?.Select(selector).ToList() ?? new List<TDestination>(),
                PageNumber = source.PageNumber,
                PageSize = source.PageSize,
                TotalCount = source.TotalCount,
                TotalPages = source.TotalPages
            };
        }

        /// <summary>
        /// Loads every page for operations that must see the full match set
        /// (deletes and child collections), using the repository maximum page size.
        /// </summary>
        public static async Task<List<T>> ReadAllPagesAsync<T>(
            Func<int, int, CancellationToken, Task<PagedResult<T>>> fetchPage,
            CancellationToken cancellationToken = default)
        {
            var all = new List<T>();
            var pageNumber = DefaultPageNumber;

            while (true)
            {
                cancellationToken.ThrowIfCancellationRequested();

                var page = await fetchPage(pageNumber, MaxPageSize, cancellationToken);
                if (page.Items is { Count: > 0 })
                    all.AddRange(page.Items);

                if (page.TotalPages <= pageNumber)
                    break;

                pageNumber++;
            }

            return all;
        }
    }
}
