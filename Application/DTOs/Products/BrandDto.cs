namespace CommerceShop.Application.DTOs.Products
{
    public class BrandDto
    {
        public int Id { get; set; }

        [Required]
        public string Name { get; set; } = string.Empty;

        public string? Description { get; set; }

        [Required]
        public string Slug { get; set; } = null!;

        public bool IsActive { get; set; } = true;

        public string? ImageUrl { get; set; }

        public IFormFile? ImageFile { get; set; }
    }
}
