namespace CommerceShop.Application.DTOs.Orders
{
    public class OrderDetailsDto
    {
        public OrderDto orderDto { get; set; }
        public List<OrderItemsDto> orderitemsdtos { get; set; }
        public List<OrderStatusHistoryDto> orderstatusHistorydto { get; set; }
    }
}
