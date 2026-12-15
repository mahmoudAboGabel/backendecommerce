namespace CommerceShop.Infrastructure.Repositories.Useres
{
    public class CitieRepo : GenaricRepository<Citie> ,ICitieRepo
    {
        private readonly AppDbContext _context;

        public CitieRepo(AppDbContext context) : base(context) 
        {
            _context = context;
        }
        public async Task<IEnumerable<CitieDto>> GetAllCitiesAsync(CancellationToken cancellation = default)
        {
            return await _context.Cities
                .AsNoTracking()
                .Select(c => new CitieDto
                {
                    Id = c.Id,
                    Name = c.Name,
                    ShippingPrice = c.ShippingPrice,
                    Notes = c.Notes
                })
                .ToListAsync(cancellation);
        }
    }
}
