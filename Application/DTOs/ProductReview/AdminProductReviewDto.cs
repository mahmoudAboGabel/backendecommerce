namespace CommerceShop.Application.DTOs.ProductReview
{
    public class AdminProductReviewDto : ProductReviewDto
    {
        public string? Email { get; set; }

        public string? PhoneNumber { get; set; }

        public string ApplicationUserID { get; set; } = null!;
    }
}
