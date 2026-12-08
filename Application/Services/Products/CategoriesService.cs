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
        public async Task<List<CategoryDto>> GetAllAsync()
        {
            var cates = await _CategoryRepository.GetAllAsync();
            return cates.Select(x => new CategoryDto {
                Id = x.Id,
                Name = x.Name,
                Description = x.Description,
                slug = x.Slug,
                IsActive = x.IsActive
            }).ToList();
        }
        public async Task<List<CategoryDto>> GetAllForUserAsync()
        {
            var cates = await _CategoryRepository.FindAsync(c => c.IsActive == true);

            return cates.Select(x => new CategoryDto {
                Id = x.Id,
                Name = x.Name,
                Description = x.Description,
                slug = x.Slug,
                IsActive = x.IsActive
            }).ToList();

        }
        public async Task<CategoryDto> GetAsync(string slug)
        {
            var cate = await _CategoryRepository.GetByIdAsync(slug);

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
        public async Task AddAsync(CategoryDto dto)
        {
            Category Category = new Category
            {
                Name = dto.Name,
                Description = dto.Description,
                Slug = dto.slug,
                IsActive = dto.IsActive
            };
            // التأكد ان ال slug مش متكرر
            var item = await _CategoryRepository.Unique(dto.slug);
            if (item != null)
                throw new WrongException($"Slug Is Already Exist , Category {item.Name}");
            await _CategoryRepository.AddAsync(Category);
            await _unitOfWork.SaveChangesAsync();
        }
        public async Task UpdateAsync(int Id, CategoryDto dto)
        {
            var category = await _CategoryRepository.GetByIdAsync(Id);

            if (category == null)
                throw new KeyNotFoundException("Category not found");
            // Exist slug
            var item = await _CategoryRepository.Unique(dto.slug);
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

            await _unitOfWork.SaveChangesAsync();
        }

        public async Task DeleteAsync(
            int Id,
            bool ExistProduct = false,
            bool ExistSubCategory = false,
            bool ExistdeleteSubcat = false)
        {
            await _unitOfWork.BeginTransactionAsync();

            try
            {
                // 1. Get Category
                Category category =
                    await _CategoryRepository.GetByIdAsync(Id);

                if (category == null)
                    throw new KeyNotFoundException("Category not found");

                // 2. Handle Products
                if (!ExistProduct)
                {
                    var existProduct =
                        await _ProductsRepository.GetByExpretionAsync(
                            p => p.CategoryId == category.Id);

                    if (existProduct != null)
                        throw new WrongException(
                            $"Category {category.Name} is connected to {existProduct.Name}");
                }
                else
                {
                    var products =
                        await _ProductsRepository.FindAsync(
                            p => p.CategoryId == category.Id);

                    foreach (var product in products)
                    {
                        await _ProductService.Delete(product.Id);
                    }
                }

                // 3. Handle SubCategories
                if (!ExistSubCategory)
                {
                    var existSub =
                        await _SubCategoryRepository.GetByExpretionAsync(
                            p => p.CategoryId == category.Id);

                    if (existSub != null)
                        throw new WrongException(
                            $"Category {category.Name} is connected to {existSub.Name}");
                }
                else
                {
                    var subCategories =
                        await _SubCategoryRepository.FindAsync(
                            p => p.CategoryId == category.Id);

                    foreach (var subCategory in subCategories)
                    {
                        await _subCategoryService.DeleteAsync(
                            subCategory.Id,
                            ExistdeleteSubcat);
                    }
                }

                // 4. Delete Category
                _CategoryRepository.Delete(category);

                // 5. Save Changes
                await _unitOfWork.SaveChangesAsync();

                // 6. Commit Transaction
                await _unitOfWork.CommitTransactionAsync();
            }
            catch
            {
                // 7. Rollback if anything fails
                await _unitOfWork.RollbackAsync();

                throw;
            }
        }
    }
}
