namespace CommerceShop.Application.Interfaces.OverView
{
    public interface IOverViewService
    {
        Task<List<SalesByCategoryDto>> SalesByCate();
        Task<OverViewDto> KPIs();
        Task<List<OrderDto>> Recentorders();
        Task<List<TopRatedProductDto>> GetTopRatedProductsAsync(
            decimal minAverageRating,
            int top);

        // داخل IOrderDachboardService
        Task<RevenueOverviewDto> GetRevenueOverviewAsync(
            int days, CancellationToken ct = default);
        Task<List<ProductDto>> GetLowProduct();
    }
}
