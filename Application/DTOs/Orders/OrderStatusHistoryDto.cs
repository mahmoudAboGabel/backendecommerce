namespace CommerceShop.Application.DTOs.Orders
{
    public class OrderStatusHistoryDto
    {
        public string OrderStatus { get; set; }
        public string Notes { get; set; }
        public DateTime ChangedAt { get; set; }
    }
}
