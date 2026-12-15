namespace CommerceShop.Models.Interfaces.ProductReview
{
    public interface IProductReviewRepository : IGenaricRepository<Models.Product.ProductReview>
    {
        Task<Models.Product.ProductReview?> GetByIdWithDetailsAsync(int id);

        Task<PagedResult<Models.Product.ProductReview>> GetProductReviewsAsync(
            int productId,
            PaginationQuery page);
        Task<PagedResult<Models.Product.ProductReview>> GetAllReviewsAsync(PaginationQuery page);
    }
}
