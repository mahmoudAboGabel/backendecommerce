namespace CommerceShop.Application.Services.Products
{
    public class ProductVideosService : IProductVediosService
    {
        private readonly IProductVedioRepository _ProductVedioRepository;
        private readonly IUnitOfWork _UnitOfWork;
        public ProductVideosService(
            IProductVedioRepository ProductVedioRepository,
            IUnitOfWork unitOfWork)
        {
            _ProductVedioRepository = ProductVedioRepository;
            _UnitOfWork = unitOfWork;
        }
        public async Task<List<ProductVideoDto>> GetVedios(
            int productId,
            CancellationToken cancellationToken = default)
        {
            var productvedios = await Pagination.ReadAllPagesAsync(
                (page, size, ct) => _ProductVedioRepository.FindAsync(
                    page,
                    size,
                    pi => pi.ProductId == productId,
                    ct),
                cancellationToken);
            List<ProductVideoDto> data = new List<ProductVideoDto>();
            foreach (var productvedio in productvedios)
            {
                ProductVideoDto dto = new ProductVideoDto
                {
                    Id = productvedio.Id,
                    VideoUrl = productvedio.VideoUrl,
                    Ismain = productvedio.IsMain,
                };
                data.Add(dto);
            }
            return data;
        }
        public async Task<bool> Update(int Id, ProductVideoDto dto, CancellationToken cancellationToken = default)
        {
            var Exist = await _ProductVedioRepository.ExistsAsync(pi => pi.Id == Id, cancellationToken);
            if (Exist)
            {
                var productvedio = await _ProductVedioRepository.GetByIdAsync(Id, cancellationToken);
                productvedio.VideoUrl = dto.VideoUrl;
                productvedio.IsMain = dto.Ismain;
                await _UnitOfWork.SaveChangesAsync(cancellationToken);
                return true;
            }
            else
            {
                throw new NotFoundException("Vedio Not Found");
            }
        }
    }
}
