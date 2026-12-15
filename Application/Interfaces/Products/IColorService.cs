namespace CommerceShop.Application.Interfaces.Products
{
    public interface IColorService
    {
        // just for admin
        Task<List<ColorDto>> GetAllAsync(CancellationToken cancellationToken);
        Task<ColorDto> GetAsync(int Id);
        Task AddAsync(ColorDto dto);
        Task UpdateAsync(int Id, ColorDto dto);
        Task DeleteAsync(int Id, CancellationToken cancellationToken);
    }
}
