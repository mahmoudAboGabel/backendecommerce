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
        public async Task<List<ProductImageDto>> GetImages(int productId,CancellationToken cancellation)
        {
            var productimages = await _ProductImageRepository.FindAsync(pi => pi.ProductId == productId, cancellation);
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
        public async Task<bool> Update(int Id, ProductImageDto dto)
        {
            var Exist = await _ProductImageRepository.ExistsAsync(pi => pi.Id == Id);
            if (Exist)
            {
                var productimage = await _ProductImageRepository.GetByIdAsync(Id);
                productimage.ImageUrl = dto.ImageUrl;
                productimage.IsMain = dto.Ismain;
                await _UnitOfWork.SaveChangesAsync();
                return true;
            }
            else
            {
                throw new NotFoundException("Image Not Found");
            }
        }
    }
}
