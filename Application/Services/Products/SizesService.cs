namespace CommerceShop.Application.Services.Products
{
    public class SizesService : ISizeService
    {
        private readonly ISizeRepository _sizeRepository;
        private readonly IUnitOfWork _unitOfWork;
        public SizesService(ISizeRepository sizeRepository, IUnitOfWork unitOfWork)
        {
            _sizeRepository = sizeRepository;
            _unitOfWork = unitOfWork;
        }
        // to just admin
        public async Task<List<SizeDto>> GetAllAsync(CancellationToken cancellation)
        {
            var sizes = await _sizeRepository.GetAllAsync(cancellation);
            List<SizeDto> SizeDtos = new List<SizeDto>();
            foreach (var size in sizes)
            {
                SizeDto dto = new SizeDto
                {
                    Id = size.Id,
                    Name = size.Name,
                };
                SizeDtos.Add(dto);
            }
            return SizeDtos;
        }
        public async Task<SizeDto> GetAsync(int Id)
        {
            var size = await _sizeRepository.GetByIdAsync(Id);
            SizeDto dto = new SizeDto
            {
                Id = size.Id,
                Name = size.Name,
            };
            return dto;
        }
        public async Task AddAsync(SizeDto dto)
        {
            var Size = new Size
            {
                Name = dto.Name,
            };
            await _sizeRepository.AddAsync(Size);
            await _unitOfWork.SaveChangesAsync();
        }
        public async Task UpdateAsync(int Id, SizeDto dto)
        {
            Size? Size = await _sizeRepository.GetByIdAsync(Id);
            if (Size == null)
            {
                throw new KeyNotFoundException("Size not found");
            }
            Size.Name = dto.Name;
            _sizeRepository.Update(Size);
            await _unitOfWork.SaveChangesAsync();
        }
        public async Task DeleteAsync(int Id,CancellationToken cancellation)
        {
            var Size = await _sizeRepository.GetByExpretionAsync(x => x.Id == Id, cancellation, x => x.Products);
            if (Size == null)
            {
                throw new KeyNotFoundException("Size not found");
            }
            bool exist = Size.Products.Any();
            if (exist)
                throw new WrongException($"This Size {Size.Name} Is Connected To Products");
            _sizeRepository.Delete(Size);
            await _unitOfWork.SaveChangesAsync();
        }
    }
}