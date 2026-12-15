namespace CommerceShop.Application.Interfaces.Products
{
    public interface IProductVediosService
    {
        Task<List<ProductVideoDto>> GetVedios(int productId, CancellationToken cancellation);
        Task<bool> Update(int Id, ProductVideoDto dto);
    }
}
