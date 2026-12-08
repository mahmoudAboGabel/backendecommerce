namespace CommerceShop.Application.DTOs.Products
{
    public class UpdateProductMediaDto
    {
        public int ProductId { get; set; }

        // New Images
        public List<IFormFile>? ImageFiles { get; set; }

        // Images to delete
        public List<string>? ImageIdsToDelete { get; set; }

        // Select main image
        public string? MainImageId { get; set; }

        // New Videos
        public List<IFormFile>? VideoFiles { get; set; }

        // Videos to delete
        public List<string>? VideoIdsToDelete { get; set; }

        // Select main video
        public string? MainVideoId { get; set; }
    }
}