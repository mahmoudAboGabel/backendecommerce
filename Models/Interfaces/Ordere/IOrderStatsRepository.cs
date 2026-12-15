namespace CommerceShop.Models.Interfaces.Ordere
{
    public interface IOrderStatsRepository : IGenaricRepository<OrderStatus>
    {
        Task<List<OrderStatsDto>> GetOrderStutsAsync();
        Task<string> GetOrderStatus(int id);
    }
}
