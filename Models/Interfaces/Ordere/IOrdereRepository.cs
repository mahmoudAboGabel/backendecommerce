namespace CommerceShop.Models.Interfaces.Ordere
{
    public interface IOrdereRepository : IGenaricRepository<Order>
    {
        Task<PagedResult<OrderDto>> GetOrderOverview(PaginationQuery page);
        Task<OrderDetailsDto?> GetOrderDetailsAsync(string orderNumber, CancellationToken cancellation = default);
        Task<PagedResult<OrderDto>> RecentOrders(PaginationQuery page);
        // داخل IOrdereRepository (واحذف GetDailyTotalsAsync القديمة لو ضفتها)
        Task<List<OrderAmountDto>> GetOrderAmountsAsync(
            DateTime fromUtc, DateTime toUtc, CancellationToken ct = default);
        
    }
}
