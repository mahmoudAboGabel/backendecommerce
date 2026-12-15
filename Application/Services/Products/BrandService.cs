namespace CommerceShop.Application.Services.Products
{
    public class BrandService : IBrandService
    {
        private readonly IBrandRepository _brandRepository;
        private readonly IFileService _FileService;
        private readonly IUnitOfWork _unitOfWork;
        public BrandService(IBrandRepository brandRepository, IFileService fileService, IUnitOfWork unitOfWork)
        {
            _brandRepository = brandRepository;
            _FileService = fileService;
            _unitOfWork = unitOfWork;
        }
        // to just admin
        public async Task<List<BrandDto>> GetAllAsync(CancellationToken cancellation)
        {
            var Brands = await _brandRepository.GetAllAsync(cancellation);
            return Brands.Select(item => new BrandDto
            {
                Id = item.Id,
                Name = item.Name,
                Description = item.Description,
                Slug = item.Slug,
                ImageUrl = item.LogoUrl,
                IsActive = item.IsActive,
            }).ToList();
        }
        // for just user
        public async Task<List<BrandDto>> GetActiveAllAsync(CancellationToken cancellationToken)
        {
            var Brands = await _brandRepository.FindAsync(b => b.IsActive == true, cancellationToken);
            return Brands.Select(item => new BrandDto
            {
                Id = item.Id,
                Name = item.Name,
                Description = item.Description,
                Slug = item.Slug,
                ImageUrl = item.LogoUrl,
                IsActive = item.IsActive,
            }).ToList();
        }
        public async Task<BrandDto> GetAsync(string slug)
        {
            var brand = await _brandRepository.GetBySlugAsync(slug);

            if (brand == null)
                throw new NotFoundException("Brand Is Not Found!");

            BrandDto dto = new BrandDto
            {
                Id = brand.Id,
                Name = brand.Name,
                Description = brand.Description,
                Slug = brand.Slug,
                ImageUrl = brand.LogoUrl ?? "\\wwwroot\\uploads\\Brand\\images\\defultimage.png",
                IsActive = brand.IsActive,
            };
            return dto;
        }
        public async Task AddAsync(BrandDto dto)
        {
            string logourl = await _FileService.SaveImagesAsync(dto.ImageFile, "Brand");
            Brand brand = new Brand
            {
                Name = dto.Name,
                Description = dto.Description,
                Slug = dto.Slug,
                LogoUrl = logourl ?? "\\wwwroot\\uploads\\Brand\\images\\defultimage.png",
                IsActive = dto.IsActive,
            };
            // التأكد ان ال slug مش متكرر
            var item = await _brandRepository.Unique(dto.Slug);
            if (item != null)
                throw new WrongException($"Slug Is Already Exist , Brand {item.Name}");
            await _brandRepository.AddAsync(brand);
            await _unitOfWork.SaveChangesAsync();
        }
        public async Task UpdateAsync(int Id, BrandDto dto)
        {
            Brand? brand = await _brandRepository.GetByIdAsync(Id);

            if (brand == null)
                throw new KeyNotFoundException("Brand not found");
            // Exist slug
            var item = await _brandRepository.Unique(dto.Slug);
            // يتم فحص اذا كان ال slug موجود في اي منتج في الجدول ولا لاء عدا المنتج نفسو
            if (item != null)
            {
                if (item.Id != Id)
                    throw new WrongException($"Slug Is Already Exist , Brand {item.Name}");
            }
            brand.Name = dto.Name;
            brand.Description = dto.Description;
            brand.IsActive = dto.IsActive;

            if (dto.ImageFile != null && dto.ImageFile.Length > 0)
            {
                string oldImage = brand.LogoUrl;

                string newImage = await _FileService.SaveImagesAsync(
                    dto.ImageFile, "Brand");

                brand.LogoUrl = newImage;

                if (!string.IsNullOrEmpty(oldImage))
                    await _FileService.DeleteFile(oldImage);
            }

            _brandRepository.Update(brand);

            await _unitOfWork.SaveChangesAsync();
        }
        public async Task UpdateStateAsync(int id, bool IsActive)
        {
            var brand = await _brandRepository.GetByIdAsync(id);
            brand.IsActive = IsActive;
            _brandRepository.Update(brand);
            await _unitOfWork.SaveChangesAsync();
        }

        public async Task DeleteAsync(int Id,CancellationToken cancellatio = default)
        {
            Brand? brand = await _brandRepository.GetByExpretionAsync(x => x.Id == Id, cancellatio, x => x.Products);
            if (brand == null)
            {
                throw new KeyNotFoundException("brand not found");
            }
            bool exist = brand.Products.Any();
            if (exist)
                throw new WrongException($"This Brand {brand.Name} Is Connected To Products");
            _brandRepository.Delete(brand);
            await _FileService.DeleteFile(brand.LogoUrl);
            await _unitOfWork.SaveChangesAsync(cancellatio);
        }
    }
}