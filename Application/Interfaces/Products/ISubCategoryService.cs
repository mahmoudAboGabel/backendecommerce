namespace CommerceShop.Application.Interfaces.Products
{
    public interface ISubCategoryService
    {
        // just for admin
        Task<List<SubCategoryDto>> GetAllAsync(CancellationToken cancellationToken = default);
        Task<List<SubCategoryDto>> GetAllForUserAsync(CancellationToken cancellation = default);
        Task<SubCategoryDto> GetAsync(string slug);
        Task AddAsync(SubCategoryDto dto, CancellationToken cancellationToken = default);
        Task UpdateAsync(int Id, SubCategoryDto dto, CancellationToken cancellationToken = default);
        Task DeleteAsync(int Id, bool Exist = false, CancellationToken cancellationToken = default);
    }
}
