namespace CommerceShop.Application.Interfaces.Products
{
    public interface IBrandService
    {
        // just for admin
        Task<PagedResult<BrandDto>> GetAllAsync(
            int pageNumber = 1,
            int pageSize = 10,
            CancellationToken cancellationToken = default);
        // just for user
        Task<PagedResult<BrandDto>> GetActiveAllAsync(
            int pageNumber = 1,
            int pageSize = 10,
            CancellationToken cancellationToken = default);
        Task<BrandDto> GetAsync(string slug, CancellationToken cancellationToken = default);
        Task AddAsync(BrandDto dto, CancellationToken cancellationToken = default);
        Task UpdateAsync(int Id, BrandDto dto, CancellationToken cancellationToken = default);
        Task UpdateStateAsync(int id, bool IsActive, CancellationToken cancellationToken = default);
        Task DeleteAsync(int Id, CancellationToken cancellationToken = default);
    }
}
