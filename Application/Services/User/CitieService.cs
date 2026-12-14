namespace CommerceShop.Application.Services.User
{
    public class CitieService : ICitieService
    {
        private readonly ICitieRepo _citieRepo;
        private readonly IUserRepository _userRepository;
        private readonly IUseresService _UseresService;
        private readonly IUnitOfWork _UnitOfWork;
        public CitieService(
            ICitieRepo citieRepo,
            IUserRepository userRepository,
            IUseresService useresService,
            IUnitOfWork unitOfWork)
        {
            _citieRepo = citieRepo;
            _userRepository = userRepository;
            _UseresService = useresService;
            _UnitOfWork = unitOfWork;
        }
        public async Task<IEnumerable<CitieDto>> GetAllCitiesAsync()
        {
            return await _citieRepo.GetAllCitiesAsync();
        }
        public async Task<CitieDto?> GetByIdAsync(int id)
        {
            var city = await _citieRepo.GetByIdAsync(id);
            if (city is null)
                return null;

            return new CitieDto
            {
                Id = city.Id,
                Name = city.Name,
                ShippingPrice = city.ShippingPrice,
                Notes = city.Notes
            };
        }

        public async Task CreateAsync(CitieDto dto)
        {
            var city = new Citie
            {
                Name = dto.Name.Trim(),
                ShippingPrice = dto.ShippingPrice,
                Notes = dto.Notes
            };

            await _citieRepo.AddAsync(city);
            await _UnitOfWork.SaveChangesAsync();
        }

        public async Task<bool> UpdateAsync(int id, CitieDto dto)
        {
            var city = await _citieRepo.GetByIdAsync(id);
            if (city is null)
                return false;

            city.Name = dto.Name.Trim();
            city.ShippingPrice = dto.ShippingPrice;
            city.Notes = dto.Notes;

            _citieRepo.Update(city);
            await _UnitOfWork.SaveChangesAsync();
            return true;
        }

        public async Task<bool> DeleteAsync(int id, bool Exist, CancellationToken cancellationToken = default)
        {
            var city = await _citieRepo.GetByIdAsync(id, cancellationToken);
            if (city is null)
                return false;

            var citys = await _userRepository.ExistsAsync(u => u.CityId == city.Id, cancellationToken);

            if (citys)
            {
                if(Exist)
                {
                    var useres = await Pagination.ReadAllPagesAsync(
                        (page, size, ct) => _userRepository.FindAsync(
                            page, size, u => u.CityId == city.Id, ct),
                        cancellationToken);
                    foreach(var user in useres)
                    {
                        await _UseresService.Delete(user.Id, cancellationToken);
                    }
                }
                else
                {
                    throw new WrongException($"This City {city.Name} Connected To This Useres");
                }
            }

            _citieRepo.Delete(city);
            await _UnitOfWork.SaveChangesAsync(cancellationToken);
            return true;
        }
    }
}
