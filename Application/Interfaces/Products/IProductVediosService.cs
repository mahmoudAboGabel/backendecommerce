namespace CommerceShop.Application.Interfaces.Products
{
    public interface IProductVediosService
    {
        Task<List<ProductVideoDto>> GetVedios(int VedioId);
        Task<bool> Update(int Id, ProductVideoDto dto);
    }
}
