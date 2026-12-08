namespace CommerceShop.Application.DTOs.Products
{
    public class ProductDto
    {
        public int Id { get; set; }
        public string ProductName { get; set; } = string.Empty;

        public string? Description { get; set; }
        public string? MainImage { get; set; }
        public string? slug { get; set; }
        public decimal Price { get; set; }
        public decimal? PurchasePrice { get; set; }
        public decimal? averageRating { get; set; }
        public int? reviewsCount { get; set; }
        public int StockQuantity { get; set; }

        public bool IsActive { get; set; }
        public DateTime CreatedAt { get; set; }
        public string ColorName { get; set; } = string.Empty;

        public string SizeName { get; set; } = string.Empty;

        public string BrandName { get; set; } = string.Empty;

        public string CategoryName { get; set; } = string.Empty;

        public string SubcategoryName { get; set; } = string.Empty;

        public string? DiscountName { get; set; }
        public int? DiscountId { get; set; }

        // product media
        public List<string?>? ImageUrl { get; set; }
        public List<string?>? VedioUrl { get; set; }
    }
}
