namespace CommerceShop.Application.DTOs.Orders
{
    public class CartItemDto
    {
        public int ProductId { get; set; }
        public string? Name { get; set; }
        public string? Description { get; set; }

        public string? Size { get; set; }
        public string? Color { get; set; }
        public string? Brand { get; set; }
        public string? Category { get; set; }
        public string? SubCategory { get; set; }

        public decimal Price { get; set; }

        public int Quantity { get; set; }

        public decimal SubTotal { get; set; }

        public List<string?>? ImageUrl { get; set; }
        public List<string?>? VedioUrl { get; set; }

        public int? DiscountId { get; set; }
        public string? DiscountCode { get; set; }
        // بناء عبى discuount ID يتم تحديد الخصم
        // خصم ثابت
        public decimal DiscountAmount { get; set; } = 0;

        // Insert a sample promotional rule (e.g., Buy 2 of Product #10, Get 1 of Product #15 free)
        // Buy 5 or more units of Product #20, get a fixed 50.00 discount value or percentage equivalent
        public int? GiftProductId { get; set; }
        public int? GiftQuantity { get; set; }
    }
}
