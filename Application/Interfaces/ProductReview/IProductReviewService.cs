namespace CommerceShop.Application.Interfaces.ProductReview
{
    public interface IProductReviewService
    {
        // Customer
        Task AddReviewAsync(CreateProductReviewDto dto, string userId);

        Task<PagedResult<ProductReviewDto>> GetProductReviewsAsync(int productId, PaginationQuery page);

        Task UpdateReviewAsync(
            int reviewId,
            UpdateProductReviewDto dto,
            string userId);

        Task DeleteReviewAsync(int reviewId, string userId);

        // Admin
        Task<PagedResult<AdminProductReviewDto>> GetAllReviewsForAdminAsync(PaginationQuery page);

        Task DeleteReviewByAdminAsync(int reviewId);
    }
}
