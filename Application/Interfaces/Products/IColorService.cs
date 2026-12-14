namespace CommerceShop.Application.Interfaces.Products
{
    public interface IColorService
    {
        // just for admin
        Task<PagedResult<ColorDto>> GetAllAsync(
            int pageNumber = 1,
            int pageSize = 10,
            CancellationToken cancellationToken = default);
        Task<ColorDto> GetAsync(int Id, CancellationToken cancellationToken = default);
        Task AddAsync(ColorDto dto, CancellationToken cancellationToken = default);
        Task UpdateAsync(int Id, ColorDto dto, CancellationToken cancellationToken = default);
        Task DeleteAsync(int Id, CancellationToken cancellationToken = default);
    }
}
