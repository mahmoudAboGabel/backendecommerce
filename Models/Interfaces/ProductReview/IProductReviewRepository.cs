namespace CommerceShop.Models.Interfaces.ProductReview
{
    public interface IProductReviewRepository : IGenaricRepository<Models.Product.ProductReview>
    {
        Task<Models.Product.ProductReview?> GetByIdWithDetailsAsync(int id);

        Task<IEnumerable<Models.Product.ProductReview>> GetProductReviewsAsync(int productId);

        Task<IEnumerable<Models.Product.ProductReview>> GetAllReviewsAsync();
    }
}
