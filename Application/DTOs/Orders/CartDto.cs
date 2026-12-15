namespace CommerceShop.Application.DTOs.Orders
{
    // Orders
    public class CartDto
    {
        public string ApplicationUserID { get; set; } = null!;

        public decimal ShippingAmount { get; set; }

        public string? CouponCode { get; set; }
        public decimal Discount { get; set; } = 0;

        public string? Notes { get; set; }
        [Required]
        public int PaymentMethod { get; set; }

        public decimal TotalAmount { get; set; }

        // Orders Details
        public List<CartItemDto> Items { get; set; } = new();
    }
}
