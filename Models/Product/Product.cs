namespace CommerceShop.Models.Product
{
    // [Index(nameof(CategoryId), nameof(Slug), IsUnique = true)]
    //[Index(nameof(Slug), IsUnique = true)]
    public class Product
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [MaxLength(150)]
        public string Name { get; set; } = string.Empty;
        [Required]
        [MaxLength(150)]
        public string Slug { get; set; } 

        [MaxLength(1000)]
        public string? Description { get; set; }

        [Required]
        [Column(TypeName = "decimal(18,2)")]
        [Range(0.01, double.MaxValue)]
        public decimal Price { get; set; }

        [Required]
        [Column(TypeName = "decimal(18,2)")]
        [Range(0.01, double.MaxValue)]
        public decimal PurchasePrice { get; set; }

        [Required]
        [Range(0, int.MaxValue)]
        public int StockQuantity { get; set; }

        public bool IsActive { get; set; } = true;

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;


        // Foreign Keys

        [Required]
        public int SizeId { get; set; }

        [Required]
        public int ColorId { get; set; }

        [Required]
        public int BrandId { get; set; }

        [Required]
        public int CategoryId { get; set; }

        [Required]
        public int SubCategoryId { get; set; }

        public int? DiscountId { get; set; }

        // Navigation Properties

        [ForeignKey(nameof(SizeId))]
        public Size Size { get; set; } = null!;

        [ForeignKey(nameof(ColorId))]
        public Color Color { get; set; } = null!;

        [ForeignKey(nameof(BrandId))]
        public Brand Brand { get; set; } = null!;

        [ForeignKey(nameof(CategoryId))]
        public Category Category { get; set; } = null!;

        [ForeignKey(nameof(SubCategoryId))]
        public SubCategory SubCategory { get; set; } = null!;

        [ForeignKey(nameof(DiscountId))]
        public Discounts? discount { get; set; }

        // Images
        public ICollection<ProductImage> Images { get; set; }
            = new List<ProductImage>();
        public ICollection<ProductVideo> Vedios { get; set; }
            = new List<ProductVideo>();

        public ICollection<DiscountRule> BuyProductRules { get; set; }
             = new List<DiscountRule>();
        public ICollection<DiscountRule> GiftProductRules { get; set; }
            = new List<DiscountRule>();
        public ICollection<OrderItem> OrderItems { get; set; }
            = new List<OrderItem>();
        public ICollection<ProductReview> productreview { get; set; }
            = new List<ProductReview>();
    }
}
