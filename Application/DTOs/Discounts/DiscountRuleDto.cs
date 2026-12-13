namespace CommerceShop.Application.DTOs.Discounts
{
    public class DiscountRuleDto
    {
        public int Id { get; set; }
        [Required]
        public int DiscountId { get; set; }

        [Required]
        public int BuyProductId { get; set; }
        public string? BuyProductName { get; set; }
        public string? BuyProductImage { get; set; }

        public int GiftProductId { get; set; }
        public string? GiftProductName { get; set; }
        public string? GiftProductImage { get; set; }

        [Required]
        public int BuyQuantity { get; set; } = 1;

        [Required]
        public int GiftQuantity { get; set; } = 0;

        [Required]
        [Column(TypeName = "decimal(18,2)")]
        public decimal DiscountValue { get; set; } = 0;

        public string Description { get; set; } = string.Empty;

        public bool IsActive { get; set; } = true;
    }
}
