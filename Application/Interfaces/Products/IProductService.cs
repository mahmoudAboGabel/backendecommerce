namespace CommerceShop.Application.Interfaces.Products
{
    public interface IProductService
    {
        Task<List<ProductDto>> GetProductAll();
        Task<List<ProductDto>> GetActiveProductAll();
        Task<ProductDto?> GetProdcutById(string slug);
        Task<ProductDto?> GetProdcutforUserById(string slug);
        Task StateProduct(int productId, bool Active);
        Task AddProductAsync(Add_UpdateProductDto dto);
        Task UpdateProductAsync(int ProductId, Add_UpdateProductDto dto);
        Task UpdateProductMediaAsync(UpdateProductMediaDto dto);
        Task Delete(int productId, CancellationToken cancellationToken = default);
    }
}
