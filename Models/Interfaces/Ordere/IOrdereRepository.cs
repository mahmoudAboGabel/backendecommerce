namespace CommerceShop.Models.Interfaces.Ordere
{
    public interface IOrdereRepository : IGenaricRepository<Order>
    {
        Task<string> GetOrderStatus(int id);
        Task<Order?> GetOrderDetailsByIDAsync(int id);
        Task<List<OrderDto>> GetOrderOverview();
        Task<OrderDetailsDto?> GetOrderDetailsAsync(string orderNumber);
        Task<List<OrderDto>> RecentOrders();
        // داخل IOrdereRepository (واحذف GetDailyTotalsAsync القديمة لو ضفتها)
        Task<List<OrderAmountDto>> GetOrderAmountsAsync(
            DateTime fromUtc, DateTime toUtc, CancellationToken ct = default);
        
    }
}
