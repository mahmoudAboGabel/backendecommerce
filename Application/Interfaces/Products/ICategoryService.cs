namespace CommerceShop.Application.Interfaces.Products
{
    public interface ICategoryService
    {
        // just for admin
        Task<List<CategoryDto>> GetAllAsync(CancellationToken cancellationToken);
        Task<List<CategoryDto>> GetAllForUserAsync(CancellationToken cancellationToken);
        Task<CategoryDto> GetAsync(string slug);
        Task AddAsync(CategoryDto dto);
        Task UpdateAsync(int Id, CategoryDto dto);
        Task DeleteAsync(
            int Id,
            bool ExistProduct = false,
            bool ExistSubCategory = false,
            bool ExistdeleteSubcat = false,
            CancellationToken cancellation = default);
    }
}
