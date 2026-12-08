namespace CommerceShop.Application.Interfaces.ProductReview
{
    public interface IProductReviewService
    {
        // Customer
        Task AddReviewAsync(CreateProductReviewDto dto, string userId);

        Task<IEnumerable<ProductReviewDto>> GetProductReviewsAsync(int productId);

        Task UpdateReviewAsync(
            int reviewId,
            UpdateProductReviewDto dto,
            string userId);

        Task DeleteReviewAsync(int reviewId, string userId);

        // Admin
        Task<IEnumerable<AdminProductReviewDto>> GetAllReviewsForAdminAsync();

        Task DeleteReviewByAdminAsync(int reviewId);
    }
}
