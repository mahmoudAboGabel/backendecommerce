namespace CommerceShop.Application.Interfaces.Ordere
{
    public interface IOrderDachboardService
    {
        Task<PagedResult<OrderDto>> GetOrderOverview(PaginationQuery page);
        Task<List<OrderStatsDto>> GetOrderStutsAsync();
        Task UpdateStatusAsync(int Id, int orderstatusId);
        Task<OrderDetailsDto> GetOrderDetailsAsync(string OrderNumber);
        Task AddStatusHistory(StatusHistoryDto dto);
    }
}
