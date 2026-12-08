namespace CommerceShop.Application.DTOs.Discounts
{
    public class DiscountRuleViewDto
    {
        // Buy Product
        public string BuyProductName { get; set; } = string.Empty;

        public string? BuyProductDescription { get; set; }

        public decimal BuyProductPrice { get; set; }

        public bool BuyProductIsActive { get; set; }

        public string BuyProductColorName { get; set; } = string.Empty;

        public string BuyProductSizeName { get; set; } = string.Empty;

        public string BuyProductBrandName { get; set; } = string.Empty;

        public string BuyProductCategoryName { get; set; } = string.Empty;

        public string BuyProductSubCategoryName { get; set; } = string.Empty;


        // Gift Product
        public string GiftProductName { get; set; } = string.Empty;

        public string? GiftProductDescription { get; set; }

        public decimal GiftProductPrice { get; set; }

        public bool GiftProductIsActive { get; set; }

        public string GiftProductColorName { get; set; } = string.Empty;

        public string GiftProductSizeName { get; set; } = string.Empty;

        public string GiftProductBrandName { get; set; } = string.Empty;

        public string GiftProductCategoryName { get; set; } = string.Empty;

        public string GiftProductSubCategoryName { get; set; } = string.Empty;


        // Discount Rule
        public decimal DiscountValue { get; set; }

        public string? DiscountRuleDescription { get; set; }
    }
}
