namespace CommerceShop.Application.Services.Products
{
    public class ProductImagesService : IProductImagesService
    {
        private readonly IProductImageRepository _ProductImageRepository; 
        private readonly IUnitOfWork _UnitOfWork;
        public ProductImagesService(
            IProductImageRepository productImageRepository,
            IUnitOfWork unitOfWork) 
        {
            _ProductImageRepository = productImageRepository;
            _UnitOfWork = unitOfWork;
        }
        public async Task<List<ProductImageDto>> GetImages(
            int productId,
            CancellationToken cancellationToken = default)
        {
            var productimages = await Pagination.ReadAllPagesAsync(
                (page, size, ct) => _ProductImageRepository.FindAsync(
                    page,
                    size,
                    pi => pi.ProductId == productId,
                    ct),
                cancellationToken);
            List<ProductImageDto> data = new List<ProductImageDto>();
            foreach (var productimage in productimages)
            {
                ProductImageDto dto = new ProductImageDto
                {
                    Id = productimage.Id,
                    ImageUrl = productimage.ImageUrl,
                    Ismain = productimage.IsMain,
                };
                data.Add(dto);
            }
            return data;
        }
        public async Task<bool> Update(int Id, ProductImageDto dto, CancellationToken cancellationToken = default)
        {
            var Exist = await _ProductImageRepository.ExistsAsync(pi => pi.Id == Id, cancellationToken);
            if (Exist)
            {
                var productimage = await _ProductImageRepository.GetByIdAsync(Id, cancellationToken);
                productimage.ImageUrl = dto.ImageUrl;
                productimage.IsMain = dto.Ismain;
                await _UnitOfWork.SaveChangesAsync(cancellationToken);
                return true;
            }
            else
            {
                throw new NotFoundException("Image Not Found");
            }
        }
    }
}
