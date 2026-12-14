namespace CommerceShop.Application.Interfaces.Products
{
    public interface ISizeService
    {
        // just for admin
        Task<PagedResult<SizeDto>> GetAllAsync(
            int pageNumber = 1,
            int pageSize = 10,
            CancellationToken cancellationToken = default);
        Task<SizeDto> GetAsync(int Id, CancellationToken cancellationToken = default);
        Task AddAsync(SizeDto dto, CancellationToken cancellationToken = default);
        Task UpdateAsync(int Id, SizeDto dto, CancellationToken cancellationToken = default);
        Task DeleteAsync(int Id, CancellationToken cancellationToken = default);
    }
}
