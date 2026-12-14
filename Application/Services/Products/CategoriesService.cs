namespace CommerceShop.Application.Services.Products
{
    public class CategoriesService : ICategoryService
    {
        private readonly ICategoryRepository _CategoryRepository;
        private readonly IProductsRepository _ProductsRepository;
        private readonly IProductService _ProductService;
        private readonly ISubCategoryRepository _SubCategoryRepository;
        private readonly ISubCategoryService _subCategoryService;
        private readonly IUnitOfWork _unitOfWork;
        public CategoriesService(ICategoryRepository cateRepository,
            IProductsRepository productsRepository,
            IProductService productService,
            ISubCategoryRepository subCategoryRepository,
            ISubCategoryService subCategoryService,
            IUnitOfWork unitOfWork)
        {
            _CategoryRepository = cateRepository;
            _ProductsRepository = productsRepository;
            _ProductService = productService;
            _SubCategoryRepository = subCategoryRepository;
            _subCategoryService = subCategoryService;
            _unitOfWork = unitOfWork;
        }
        // to just admin
        public async Task<PagedResult<CategoryDto>> GetAllAsync(
            int pageNumber = 1,
            int pageSize = 10,
            CancellationToken cancellationToken = default)
        {
            pageNumber = Pagination.NormalizePageNumber(pageNumber);
            pageSize = Pagination.NormalizePageSize(pageSize);

            var cates = await _CategoryRepository.GetAllAsync(pageNumber, pageSize, cancellationToken);
            return cates.Map(x => new CategoryDto {
                Id = x.Id,
                Name = x.Name,
                Description = x.Description,
                slug = x.Slug,
                IsActive = x.IsActive
            });
        }
        public async Task<PagedResult<CategoryDto>> GetAllForUserAsync(
            int pageNumber = 1,
            int pageSize = 10,
            CancellationToken cancellationToken = default)
        {
            pageNumber = Pagination.NormalizePageNumber(pageNumber);
            pageSize = Pagination.NormalizePageSize(pageSize);

            var cates = await _CategoryRepository.FindAsync(
                pageNumber,
                pageSize,
                c => c.IsActive == true,
                cancellationToken);

            return cates.Map(x => new CategoryDto {
                Id = x.Id,
                Name = x.Name,
                Description = x.Description,
                slug = x.Slug,
                IsActive = x.IsActive
            });

        }
        public async Task<CategoryDto> GetAsync(string slug, CancellationToken cancellationToken = default)
        {
            var cate = await _CategoryRepository.GetByIdAsync(slug, cancellationToken);

            if (cate == null)
                throw new NotFoundException("Category not found");

            return new CategoryDto
            {
                Id = cate.Id,
                Name = cate.Name,
                Description = cate.Description,
                IsActive = cate.IsActive
            };
        }
        public async Task AddAsync(CategoryDto dto, CancellationToken cancellationToken = default)
        {
            Category Category = new Category
            {
                Name = dto.Name,
                Description = dto.Description,
                Slug = dto.slug,
                IsActive = dto.IsActive
            };
            // التأكد ان ال slug مش متكرر
            var item = await _CategoryRepository.Unique(dto.slug, cancellationToken);
            if (item != null)
                throw new WrongException($"Slug Is Already Exist , Category {item.Name}");
            await _CategoryRepository.AddAsync(Category, cancellationToken);
            await _unitOfWork.SaveChangesAsync(cancellationToken);
        }
        public async Task UpdateAsync(int Id, CategoryDto dto, CancellationToken cancellationToken = default)
        {
            var category = await _CategoryRepository.GetByIdAsync(Id, cancellationToken);

            if (category == null)
                throw new KeyNotFoundException("Category not found");
            // Exist slug
            var item = await _CategoryRepository.Unique(dto.slug, cancellationToken);
            // يتم فحص اذا كان ال slug موجود في اي منتج في الجدول ولا لاء عدا المنتج نفسو
            if (item != null)
            {
                if (item.Id != Id)
                    throw new WrongException($"Slug Is Already Exist , category {item.Name}");
            }
            category.Name = dto.Name;
            category.Description = dto.Description;
            category.IsActive = dto.IsActive;

            _CategoryRepository.Update(category);

            await _unitOfWork.SaveChangesAsync(cancellationToken);
        }

        public async Task DeleteAsync(
            int Id,
            bool ExistProduct = false,
            bool ExistSubCategory = false,
            bool ExistdeleteSubcat = false,
            CancellationToken cancellationToken = default)
        {
            await _unitOfWork.BeginTransactionAsync(cancellationToken);

            try
            {
                // 1. Get Category
                Category category =
                    await _CategoryRepository.GetByIdAsync(Id, cancellationToken);

                if (category == null)
                    throw new KeyNotFoundException("Category not found");

                // 2. Handle Products
                if (!ExistProduct)
                {
                    var existProduct =
                        await _ProductsRepository.GetByExpretionAsync(
                            p => p.CategoryId == category.Id,
                            cancellationToken);

                    if (existProduct != null)
                        throw new WrongException(
                            $"Category {category.Name} is connected to {existProduct.Name}");
                }
                else
                {
                    var products =
                        await Pagination.ReadAllPagesAsync(
                            (page, size, ct) => _ProductsRepository.FindAsync(
                                page,
                                size,
                                p => p.CategoryId == category.Id,
                                ct),
                            cancellationToken);

                    foreach (var product in products)
                    {
                        await _ProductService.Delete(product.Id, cancellationToken);
                    }
                }

                // 3. Handle SubCategories
                if (!ExistSubCategory)
                {
                    var existSub =
                        await _SubCategoryRepository.GetByExpretionAsync(
                            p => p.CategoryId == category.Id,
                            cancellationToken);

                    if (existSub != null)
                        throw new WrongException(
                            $"Category {category.Name} is connected to {existSub.Name}");
                }
                else
                {
                    var subCategories =
                        await Pagination.ReadAllPagesAsync(
                            (page, size, ct) => _SubCategoryRepository.FindAsync(
                                page,
                                size,
                                p => p.CategoryId == category.Id,
                                ct),
                            cancellationToken);

                    foreach (var subCategory in subCategories)
                    {
                        await _subCategoryService.DeleteAsync(
                            subCategory.Id,
                            ExistdeleteSubcat,
                            cancellationToken);
                    }
                }

                // 4. Delete Category
                _CategoryRepository.Delete(category);

                // 5. Save Changes
                await _unitOfWork.SaveChangesAsync(cancellationToken);

                // 6. Commit Transaction
                await _unitOfWork.CommitTransactionAsync(cancellationToken);
            }
            catch
            {
                // 7. Rollback if anything fails
                await _unitOfWork.RollbackAsync(cancellationToken);

                throw;
            }
        }
    }
}
