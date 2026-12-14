namespace CommerceShop.Application.Interfaces.Products
{
    public interface ICategoryService
    {
        // just for admin
        Task<PagedResult<CategoryDto>> GetAllAsync(
            int pageNumber = 1,
            int pageSize = 10,
            CancellationToken cancellationToken = default);
        Task<PagedResult<CategoryDto>> GetAllForUserAsync(
            int pageNumber = 1,
            int pageSize = 10,
            CancellationToken cancellationToken = default);
        Task<CategoryDto> GetAsync(string slug, CancellationToken cancellationToken = default);
        Task AddAsync(CategoryDto dto, CancellationToken cancellationToken = default);
        Task UpdateAsync(int Id, CategoryDto dto, CancellationToken cancellationToken = default);
        Task DeleteAsync(int Id,
            bool ExistProduct = false,
            bool ExistSubCategory = false,
            bool ExistdeleteSubcat = false,
            CancellationToken cancellationToken = default);
    }
}
