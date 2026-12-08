namespace CommerceShop.Application.Interfaces.Products
{
    public interface ISizeService
    {
        // just for admin
        Task<List<SizeDto>> GetAllAsync();
        Task<SizeDto> GetAsync(int Id);
        Task AddAsync(SizeDto dto);
        Task UpdateAsync(int Id, SizeDto dto);
        Task DeleteAsync(int Id);
    }
}
