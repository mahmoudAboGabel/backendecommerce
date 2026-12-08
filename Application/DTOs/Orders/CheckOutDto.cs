namespace CommerceShop.Application.DTOs.Orders
{
    public class CheckOutDto
    {
        public string? ApplicationUserID { get; set; } 
        public string? CouponCode { get; set; }

        [Required]
        public int PaymentMethod { get; set; }

        public string? Notes { get; set; }
        public List<ShoppingCartDto?> shoppingCartDto { get; set; }
    }
}
