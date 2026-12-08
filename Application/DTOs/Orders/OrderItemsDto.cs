namespace CommerceShop.Application.DTOs.Orders
{
    public class OrderItemsDto
    {
        public string OrderNumber { get; set; }
        public string ProductName { get; set; } = string.Empty;
        public decimal UnitPrice { get; set; }
        public int Quantity { get; set; }
        public decimal DiscountAmount { get; set; } = decimal.Zero;
        public decimal FinalPrice { get; set; }

    }
}
