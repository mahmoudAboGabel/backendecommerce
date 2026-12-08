namespace CommerceShop.Application.Interfaces.Products
{
    public interface IProductImagesService
    {
        Task<List<ProductImageDto>> GetImages(int productId);
        Task<bool> Update(int Id, ProductImageDto dto);
    }
}
