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
        public async Task<PagedResult<SizeDto>> GetAllAsync(
            int pageNumber = 1,
            int pageSize = 10,
            CancellationToken cancellationToken = default)
        {
            pageNumber = Pagination.NormalizePageNumber(pageNumber);
            pageSize = Pagination.NormalizePageSize(pageSize);

            var sizes = await _sizeRepository.GetAllAsync(pageNumber, pageSize, cancellationToken);
            return sizes.Map(size => new SizeDto
            {
                Id = size.Id,
                Name = size.Name,
            });
        }
        public async Task<SizeDto> GetAsync(int Id, CancellationToken cancellationToken = default)
        {
            var size = await _sizeRepository.GetByIdAsync(Id, cancellationToken);
            SizeDto dto = new SizeDto
            {
                Id = size.Id,
                Name = size.Name,
            };
            return dto;
        }
        public async Task AddAsync(SizeDto dto, CancellationToken cancellationToken = default)
        {
            var Size = new Size
            {
                Name = dto.Name,
            };
            await _sizeRepository.AddAsync(Size, cancellationToken);
            await _unitOfWork.SaveChangesAsync(cancellationToken);
        }
        public async Task UpdateAsync(int Id, SizeDto dto, CancellationToken cancellationToken = default)
        {
            Size Size = await _sizeRepository.GetByIdAsync(Id, cancellationToken);
            Size.Name = dto.Name;
            _sizeRepository.Update(Size);
            await _unitOfWork.SaveChangesAsync(cancellationToken);
        }
        public async Task DeleteAsync(int Id, CancellationToken cancellationToken = default)
        {
            var Size = await _sizeRepository.GetByExpretionAsync(
                x => x.Id == Id,
                cancellationToken,
                x => x.Products);
            if (Size == null)
            {
                throw new KeyNotFoundException("Size not found");
            }
            bool exist = Size.Products.Any();
            if (exist)
                throw new WrongException($"This Size {Size.Name} Is Connected To Products");
            _sizeRepository.Delete(Size);
            await _unitOfWork.SaveChangesAsync(cancellationToken);
        }
    }
}
