namespace CommerceShop.Application.Services.Products
{
    public class SubCategoryService : ISubCategoryService
    {
        private readonly ISubCategoryRepository _SubCategoryRepository;
        private readonly ICategoryRepository _CategoryRepository;
        private readonly IProductsRepository _ProductsRepository;
        private readonly IProductService _ProductService;
        private readonly IUnitOfWork _unitOfWork;
        public SubCategoryService(ISubCategoryRepository subcateRepository,
            ICategoryRepository categoryRepository,
            IProductsRepository productsRepository,
            IProductService productService,
            IUnitOfWork unitOfWork)
        {
            _SubCategoryRepository = subcateRepository;
            _CategoryRepository = categoryRepository;
            _ProductsRepository = productsRepository;
            _ProductService = productService;
            _unitOfWork = unitOfWork;
        }
        // to just admin
        public async Task<PagedResult<SubCategoryDto>> GetAllAsync(
            int pageNumber = 1,
            int pageSize = 10,
            CancellationToken cancellationToken = default)
        {
            pageNumber = Pagination.NormalizePageNumber(pageNumber);
            pageSize = Pagination.NormalizePageSize(pageSize);

            var cates = await _SubCategoryRepository.GetAllAsync(pageNumber, pageSize, cancellationToken);
            return cates.Map(cate => new SubCategoryDto
            {
                Id = cate.Id,
                Name = cate.Name,
                slug = cate.Slug,
                Description = cate.Description,
                IsActive = cate.IsActive,
                CategoryId = cate.CategoryId
            });
        }
        public async Task<PagedResult<SubCategoryDto>> GetAllForUserAsync(
            int pageNumber = 1,
            int pageSize = 10,
            CancellationToken cancellationToken = default)
        {
            pageNumber = Pagination.NormalizePageNumber(pageNumber);
            pageSize = Pagination.NormalizePageSize(pageSize);

            var SubCats = await _SubCategoryRepository.FindAsync(
                pageNumber,
                pageSize,
                sub => sub.IsActive == true,
                cancellationToken);
            return SubCats.Map(cate => new SubCategoryDto
            {
                Id = cate.Id,
                Name = cate.Name,
                slug = cate.Slug,
                Description = cate.Description,
                IsActive = cate.IsActive,
                CategoryId = cate.CategoryId
            });
        }
        public async Task<SubCategoryDto> GetAsync(string slug, CancellationToken cancellationToken = default)
        {
            var cate = await _SubCategoryRepository.GetByIdAsync(slug, cancellationToken);
            SubCategoryDto dto = new SubCategoryDto
            {
                Id = cate.Id,
                Name = cate.Name,
                Description = cate.Description,
                slug = cate.Slug,
                IsActive = cate.IsActive,
                CategoryId = cate.CategoryId
            };
            return dto;
        }
        public async Task AddAsync(SubCategoryDto dto, CancellationToken cancellationToken = default)
        {
            bool exist = await _CategoryRepository.ExistsAsync(c => c.Id == dto.CategoryId, cancellationToken);
            if (exist == false)
                throw new NotFoundException("Category Not Found ,Dont try Agian");
            var item = await _SubCategoryRepository.Unique(dto.slug, cancellationToken);
            if (item != null)
                throw new WrongException($"Slug Is Already Exist , SubCategory {item.Name}");
            SubCategory Category = new SubCategory
            {
                Name = dto.Name,
                CategoryId = dto.CategoryId,
                Slug = dto.slug,
                Description = dto.Description,
                IsActive = dto.IsActive,
            };
            await _SubCategoryRepository.AddAsync(Category, cancellationToken);
            await _unitOfWork.SaveChangesAsync(cancellationToken);
        }
        public async Task UpdateAsync(int Id, SubCategoryDto dto, CancellationToken cancellationToken = default)
        {
            bool exist = await _CategoryRepository.ExistsAsync(c => c.Id == dto.CategoryId, cancellationToken);
            if (exist == false)
                throw new NotFoundException("Category Not Found ,Dont try Agian");
            // Exist slug
            var item = await _SubCategoryRepository.Unique(dto.slug, cancellationToken);
            // يتم فحص اذا كان ال slug موجود في اي منتج في الجدول ولا لاء عدا المنتج نفسو
            if (item != null)
            {
                if (item.Id != Id)
                    throw new WrongException($"Slug Is Already Exist , SubCategory {item.Name}");
            }
            SubCategory subCategory = await _SubCategoryRepository.GetByIdAsync(Id, cancellationToken);
            subCategory.Name = dto.Name;
            subCategory.Description = dto.Description;
            subCategory.Slug = dto.slug;
            subCategory.IsActive = dto.IsActive;
            subCategory.CategoryId = dto.CategoryId;
            _SubCategoryRepository.Update(subCategory);
            await _unitOfWork.SaveChangesAsync(cancellationToken);
        }

        public async Task DeleteAsync(int Id, bool Exist = false, CancellationToken cancellationToken = default)
        {
            // 1. Get SubCategory
            var subCategory =
                await _SubCategoryRepository.GetByIdAsync(Id, cancellationToken);

            if (subCategory == null)
                throw new NotFoundException("SubCategory not found");

            // 2. Get Connected Products
            var products = await Pagination.ReadAllPagesAsync(
                (page, size, ct) => _ProductsRepository.FindAsync(
                    page,
                    size,
                    p => p.SubCategoryId == subCategory.Id,
                    ct),
                cancellationToken);

            // 3. Check Products
            if (products.Any() && !Exist)
            {
                throw new WrongException(
                    $"This {subCategory.Name} is connected to products. " +
                    "Delete them first or break the connection!");
            }

            // 4. Delete Products if allowed
            if (Exist)
            {
                foreach (var product in products)
                {
                    await _ProductService.Delete(product.Id, cancellationToken);
                }
            }

            // 5. Delete SubCategory
            _SubCategoryRepository.Delete(subCategory);

            // 6. Save Changes
            await _unitOfWork.SaveChangesAsync(cancellationToken);
        }
    }
}
