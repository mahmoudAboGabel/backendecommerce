namespace CommerceShop.Application.DTOs.Useres
{
    public class OrdersHistoryDto
    {
        public string OrderNumber { get; set; }
        public string? Notes { get; set; }
        public DateTime? OrderDate { get; set; }
        public decimal ? Price { get; set; }
        public string ordersatus { get; set; }
    }
}
