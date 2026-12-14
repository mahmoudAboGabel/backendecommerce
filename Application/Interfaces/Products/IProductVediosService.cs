namespace CommerceShop.Application.Interfaces.Products
{
    public interface IProductVediosService
    {
        Task<List<ProductVideoDto>> GetVedios(int VedioId, CancellationToken cancellationToken = default);
        Task<bool> Update(int Id, ProductVideoDto dto, CancellationToken cancellationToken = default);
    }
}
