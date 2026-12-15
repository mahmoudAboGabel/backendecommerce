namespace CommerceShop.Models.Interfaces.Product
{
    public interface IProductsRepository : IGenaricRepository<Models.Product.Product>
    {
        Task<PagedResult<ProductDto>> GetProductsAllAsync(PaginationQuery page);
        Task<PagedResult<ProductDto>> GetActiveProductsAllAsync(PaginationQuery page);
        Task<ProductDto?> GetProdcutBySlug(string slug, CancellationToken cancellationToken);
        Task<ProductDto?> GetProdcutById(int Id, CancellationToken cancellationToken);
        Task<ProductDto?> GetProdcutforUserById(string slug, CancellationToken cancellationToken);
        Task<Models.Product.Product?> ProductwithImagesandVideos(int Id, CancellationToken cancellationToken);
        Task<List<TopRatedProductDto>> GetTopRatedAsync(decimal minAverageRating, int top, CancellationToken cancellationToken);
        Task<List<ProductDto>> GetLowProduct(CancellationToken cancellationToken);
    }
}
