namespace CommerceShop.Models.Interfaces.Identity
{
    public interface ICitieRepo : IGenaricRepository<Citie>
    {
        Task<IEnumerable<CitieDto>> GetAllCitiesAsync(CancellationToken cancellation = default);
    }
}
