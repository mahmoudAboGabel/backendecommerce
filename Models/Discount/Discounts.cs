namespace CommerceShop.Models.Discount
{
    public class Discounts
    {
        public int Id { get; set; }

        [Required]
        public string Name { get; set; } = null!;   // Summer Sale
        [Required]
        [MaxLength(150)]
        public string Slug { get; set; } = null!;
        // نوع الخصم
        public int DiscountTypeId { get; set; }

        [Required]
        public string DiscountImage { get; set; } = null!;

        [ForeignKey(nameof(DiscountTypeId))]
        public DiscountType DiscountType { get; set; } = null!;

        public DateTime StartDate { get; set; } = DateTime.UtcNow;

        [Range(typeof(DateTime), "2026-01-01", "2100-01-01")]
        public DateTime EndDate { get; set; } = DateTime.UtcNow.AddMonths(1);

        public bool IsActive { get; set; } = true;
        public ICollection<Product.Product> Products { get; set; } = new List<Product.Product>();
        public ICollection<OrderItem> OrderItems { get; set; } = new List<OrderItem>();
        public ICollection<DiscountRule> DiscountRules { get; set; } = new List<DiscountRule>();
    }
}
