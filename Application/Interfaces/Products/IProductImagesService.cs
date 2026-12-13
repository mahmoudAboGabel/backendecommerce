namespace CommerceShop.Application.Interfaces.Products
{
    public interface IProductImagesService
    {
        Task<List<ProductImageDto>> GetImages(int productId, CancellationToken cancellationToken = default);
        Task<bool> Update(int Id, ProductImageDto dto, CancellationToken cancellationToken = default);
    }
}
