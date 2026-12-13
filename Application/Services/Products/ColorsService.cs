namespace CommerceShop.Application.Services.Products
{
    public class ColorsService : IColorService
    {
        private readonly IColorRepository _colorRepository;
        private readonly IUnitOfWork _unitOfWork;
        public ColorsService(IColorRepository cplorRepository, IUnitOfWork unitOfWork)
        {
            _colorRepository = cplorRepository;
            _unitOfWork = unitOfWork;
        }
        // to just admin
        public async Task<PagedResult<ColorDto>> GetAllAsync(
            int pageNumber = 1,
            int pageSize = 10,
            CancellationToken cancellationToken = default)
        {
            pageNumber = Pagination.NormalizePageNumber(pageNumber);
            pageSize = Pagination.NormalizePageSize(pageSize);

            var colors = await _colorRepository.GetAllAsync(pageNumber, pageSize, cancellationToken);
            return colors.Map(color => new ColorDto
            {
                Id = color.Id,
                Name = color.Name,
            });
        }
        public async Task<ColorDto> GetAsync(int Id, CancellationToken cancellationToken = default)
        {
            var color = await _colorRepository.GetByIdAsync(Id, cancellationToken);
            ColorDto dto = new ColorDto
            {
                Id = color.Id,
                Name = color.Name,
            };
            return dto;
        }
        public async Task AddAsync(ColorDto dto, CancellationToken cancellationToken = default)
        {
            Color brand = new Color
            {
                Name = dto.Name,
            };
            await _colorRepository.AddAsync(brand, cancellationToken);
            await _unitOfWork.SaveChangesAsync(cancellationToken);
        }
        public async Task UpdateAsync(int Id, ColorDto dto, CancellationToken cancellationToken = default)
        {
            Color color = await _colorRepository.GetByIdAsync(Id, cancellationToken);
            color.Name = dto.Name;
            _colorRepository.Update(color);
            await _unitOfWork.SaveChangesAsync(cancellationToken);
        }
        public async Task DeleteAsync(int Id, CancellationToken cancellationToken = default)
        {
            Color? color = await _colorRepository.GetByExpretionAsync(
                x => x.Id == Id,
                cancellationToken,
                x => x.Products);
            if (color == null)
            {
                throw new KeyNotFoundException("color not found");
            }
            bool exist = color.Products.Any();
            if (exist)
                throw new WrongException($"This Color {color.Name} Is Connected To Products");
            _colorRepository.Delete(color);
            await _unitOfWork.SaveChangesAsync(cancellationToken);
        }
    }
}
