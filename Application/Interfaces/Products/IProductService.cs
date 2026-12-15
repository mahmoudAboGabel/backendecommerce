namespace CommerceShop.Application.Interfaces.Products
{
    public interface IProductService
    {
        Task<PagedResult<ProductDto>> GetProductAll(PaginationQuery page);
        Task<PagedResult<ProductDto>> GetActiveProductAll(PaginationQuery page);
        Task<ProductDto?> GetProdcutById(int Id, CancellationToken cancellation = default);
        Task<ProductDto?> GetProdcutforUserBySlug(string slug, CancellationToken cancellation = default);
        Task StateProduct(int productId, bool Active);
        Task AddProductAsync(Add_UpdateProductDto dto);
        Task UpdateProductAsync(
            int ProductId,
            Add_UpdateProductDto dto,
            CancellationToken cancellation = default);
        Task UpdateProductMediaAsync(UpdateProductMediaDto dto, CancellationToken cancellation = default);
        Task Delete(int productId, CancellationToken cancellationToken = default);
    }
}
