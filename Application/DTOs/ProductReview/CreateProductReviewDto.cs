namespace CommerceShop.Application.DTOs.ProductReview
{
    public class CreateProductReviewDto
    {
        [Range(1, 5)]
        public int Rating { get; set; }

        [Required]
        [MaxLength(1000)]
        public string Comment { get; set; } = null!;

        [Required]
        public int ProductId { get; set; }
    }
}
