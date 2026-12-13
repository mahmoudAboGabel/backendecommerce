namespace CommerceShop.Application.Interfaces.Products
{
    public interface IBrandService
    {
        // just for admin
        Task<List<BrandDto>> GetAllAsync();
        // just for user
        Task<List<BrandDto>> GetActiveAllAsync();
        Task<BrandDto> GetAsync(string slug);
        Task AddAsync(BrandDto dto);
        Task UpdateAsync(int Id,BrandDto dto);
        Task UpdateStateAsync(int id, bool IsActive);
        Task DeleteAsync(int Id);
    }
}
