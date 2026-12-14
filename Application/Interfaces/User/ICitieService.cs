namespace CommerceShop.Application.Interfaces.User
{
    public interface ICitieService
    {
        Task<IEnumerable<CitieDto>> GetAllCitiesAsync();
        Task<CitieDto?> GetByIdAsync(int id);
        Task CreateAsync(CitieDto dto);
        Task<bool> UpdateAsync(int id, CitieDto dto);
        Task<bool> DeleteAsync(int id, bool Exist, CancellationToken cancellationToken = default);
    }
}
