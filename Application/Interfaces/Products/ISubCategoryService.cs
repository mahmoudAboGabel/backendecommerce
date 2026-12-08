namespace CommerceShop.Application.Interfaces.Products
{
    public interface ISubCategoryService
    {
        // just for admin
        Task<List<SubCategoryDto>> GetAllAsync();
        Task<List<SubCategoryDto>> GetAllForUserAsync();
        Task<SubCategoryDto> GetAsync(string slug);
        Task AddAsync(SubCategoryDto dto);
        Task UpdateAsync(int Id, SubCategoryDto dto);
        Task DeleteAsync(int Id, bool Exist = false);
    }
}
