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
        public async Task<List<ColorDto>> GetAllAsync(CancellationToken cancellationToken)
        {
            var colors = await _colorRepository.GetAllAsync(cancellationToken);
            List<ColorDto> ColorDtos = new List<ColorDto>();
            foreach (var color in colors)
            {
                ColorDto dto = new ColorDto
                {
                    Id = color.Id,
                    Name = color.Name,
                };
                ColorDtos.Add(dto);
            }
            return ColorDtos;
        }
        public async Task<ColorDto> GetAsync(int Id)
        {
            var color = await _colorRepository.GetByIdAsync(Id);
            ColorDto dto = new ColorDto
            {
                Id = color.Id,
                Name = color.Name,
            };
            return dto;
        }
        public async Task AddAsync(ColorDto dto)
        {
            Color brand = new Color
            {
                Name = dto.Name,
            };
            await _colorRepository.AddAsync(brand);
            await _unitOfWork.SaveChangesAsync();
        }
        public async Task UpdateAsync(int Id, ColorDto dto)
        {
            Color? color = await _colorRepository.GetByIdAsync(Id);
            if (color == null)
                throw new NotFoundException("This Color Is Not Found");
            color.Name = dto.Name;
            _colorRepository.Update(color);
            await _unitOfWork.SaveChangesAsync();
        }
        public async Task DeleteAsync(int Id,CancellationToken cancellationToken)
        {
            Color? color = await _colorRepository.GetByExpretionAsync(x => x.Id == Id, cancellationToken,x => x.Products);
            if (color == null)
            {
                throw new KeyNotFoundException("color not found");
            }
            bool exist = color.Products.Any();
            if (exist)
                throw new WrongException($"This Color {color.Name} Is Connected To Products");
            _colorRepository.Delete(color);
            await _unitOfWork.SaveChangesAsync();
        }
    }
}
