namespace CommerceShop.Application.Interfaces.OverView
{
    public interface IOverViewService
    {
        Task<List<SalesByCategoryDto>> SalesByCate();
        Task<OverViewDto> KPIs(CancellationToken cancellation = default);
        Task<PagedResult<OrderDto>> Recentorders(PaginationQuery page);
        Task<List<TopRatedProductDto>> GetTopRatedProductsAsync(
            decimal minAverageRating,
            int top,
            CancellationToken cancellation = default);
        // داخل IOrderDachboardService
        Task<RevenueOverviewDto> GetRevenueOverviewAsync(
            int days, CancellationToken ct = default);
        Task<List<ProductDto>> GetLowProduct(CancellationToken cancellation = default);
    }
}
