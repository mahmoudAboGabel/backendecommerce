namespace CommerceShop.Application.DTOs.ProductReview
{
    public class ProductReviewDto
    {
        public int Id { get; set; }

        public int Rating { get; set; }

        public string Comment { get; set; } = null!;

        public int ProductId { get; set; }

        public string? ProductName { get; set; }

        public string? UserName { get; set; }

        public string? ProfileImage { get; set; }

        public DateTime CreatedAt { get; set; }
    }
}
