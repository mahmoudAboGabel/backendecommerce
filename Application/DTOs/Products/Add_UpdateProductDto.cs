namespace CommerceShop.Application.DTOs.Products
{
    public class Add_UpdateProductDto
    {
        public string Name { get; set; } = string.Empty;
        public string? Description { get; set; }
        public string Slug { get; set; }
        public decimal Price { get; set; }
        public int StockQuantity { get; set; }
        public decimal PurchasePrice { get; set; }
        public int SizeId { get; set; }
        public int ColorId { get; set; }
        public int BrandId { get; set; }
        public int CategoryId { get; set; }
        public int SubCategoryId { get; set; }

        // Optional Images
        public List<IFormFile>? ImageFiles { get; set; }

        // Optional Videos
        public List<IFormFile>? VideoFiles { get; set; }
    }

}
