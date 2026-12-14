namespace CommerceShop.Application.Interfaces.Products
{
    public interface ISubCategoryService
    {
        // just for admin
        Task<PagedResult<SubCategoryDto>> GetAllAsync(
            int pageNumber = 1,
            int pageSize = 10,
            CancellationToken cancellationToken = default);
        Task<PagedResult<SubCategoryDto>> GetAllForUserAsync(
            int pageNumber = 1,
            int pageSize = 10,
            CancellationToken cancellationToken = default);
        Task<SubCategoryDto> GetAsync(string slug, CancellationToken cancellationToken = default);
        Task AddAsync(SubCategoryDto dto, CancellationToken cancellationToken = default);
        Task UpdateAsync(int Id, SubCategoryDto dto, CancellationToken cancellationToken = default);
        Task DeleteAsync(int Id, bool Exist = false, CancellationToken cancellationToken = default);
    }
}
