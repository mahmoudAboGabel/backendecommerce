namespace CommerceShop.Models.Interfaces.Product
{
    public interface IProductsRepository : IGenaricRepository<Models.Product.Product>
    {
        Task<List<ProductDto>> GetProductsAllAsync();
        Task<List<ProductDto>> GetActiveProductsAllAsync();
        Task<ProductDto?> GetProdcutById(string slug);
        Task<ProductDto?> GetProdcutById(int Id);
        Task<ProductDto?> GetProdcutforUserById(string slug);
        Task<Models.Product.Product?> ProductwithImagesandVideos(int Id);
        Task<List<TopRatedProductDto>> GetTopRatedAsync(decimal minAverageRating, int top);
        Task<List<ProductDto>> GetLowProduct();
    }
}
