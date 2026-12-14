namespace CommerceShop.Application.Services.Discounts
{
    public class DiscountService : IDiscountService
    {
        private readonly IDiscountRepo _discountsRepo;
        private readonly IDiscountTypeRepo _discountsTypeRepo;
        private readonly IProductsRepository _ProductsRepository;
        private readonly IOrdereDetailsRepository _OrdereDetailsRepository;
        private readonly IDiscountRulesRepo _DiscountRulesRepo;
        private readonly IFileService _FileService;
        private readonly IUnitOfWork _UnitOfWork;
        public DiscountService(
            IDiscountRepo discountRepo,
            IDiscountTypeRepo discountTypeRepo,
            IProductsRepository productsRepository,
            IOrdereDetailsRepository ordereDetailsRepository,
            IDiscountRulesRepo discountRulesRepo,
            IFileService fileService,
            IUnitOfWork unitOfWork)
        {
            _discountsRepo = discountRepo;
            _discountsTypeRepo = discountTypeRepo;
            _ProductsRepository = productsRepository;
            _OrdereDetailsRepository = ordereDetailsRepository;
            _DiscountRulesRepo = discountRulesRepo;
            _FileService = fileService;
            _UnitOfWork = unitOfWork;
        }
        public async Task<PagedResult<DiscountDto>> GetAllAsync(
            int pageNumber = 1,
            int pageSize = 10,
            CancellationToken cancellationToken = default)
        {
            pageNumber = Pagination.NormalizePageNumber(pageNumber);
            pageSize = Pagination.NormalizePageSize(pageSize);

            var items = await _discountsRepo.GetAllAsync(
                pageNumber,
                pageSize,
                cancellationToken,
                d => d.DiscountType
            );
            return items.Map(s => new DiscountDto
            {
                Id = s.Id,
                Name = s.Name,
                DiscountTypeId = s.DiscountTypeId,
                DiscountType = s.DiscountType.Name,
                DiscountImage = s.DiscountImage,
                Slug = s.Slug,
                StartDate = s.StartDate,
                EndDate = s.EndDate,
                IsActive = s.IsActive,
            });
        }
        public async Task<PagedResult<DiscountDto>> GetAllACtiveAsync(
            int pageNumber = 1,
            int pageSize = 10,
            CancellationToken cancellationToken = default)
        {
            pageNumber = Pagination.NormalizePageNumber(pageNumber);
            pageSize = Pagination.NormalizePageSize(pageSize);

            var items = await _discountsRepo.FindAsync(
                pageNumber,
                pageSize,
                d => d.IsActive == true,
                cancellationToken,
                d => d.DiscountType);
            return items.Map(s => new DiscountDto
            {
                Id = s.Id,
                Name = s.Name,
                DiscountTypeId = s.DiscountTypeId,
                DiscountType = s.DiscountType.Name,
                Slug = s.Slug,
                DiscountImage = s.DiscountImage,
                StartDate = s.StartDate,
                EndDate = s.EndDate,
                IsActive = s.IsActive,
            });

        }
        public async Task AddDiscount(DiscountDto Dto, CancellationToken cancellationToken = default)
        {
            Models.Discount.Discounts Discounts = new Models.Discount.Discounts();
            // Exist Slug
            var item = await _discountsRepo.Unique(Dto.Slug, cancellationToken);
            // يتم فحص اذا كان ال slug موجود في اي منتج في الجدول ولا لاء عدا المنتج نفسو
            if (item != null)
                throw new WrongException($"Slug Is Already Exist , Discount {item.Name}");
            string imagepath = await _FileService.SaveImagesAsync(Dto.FileImage,"Discounts");
            Dto.DiscountImage = imagepath;
            Discounts.Name = Dto.Name;
            Discounts.DiscountTypeId = Dto.DiscountTypeId;
            Discounts.DiscountImage = Dto.DiscountImage;
            Discounts.Slug = Dto.Slug;
            Discounts.StartDate = Dto.StartDate;
            Discounts.EndDate = Dto.EndDate;
            Discounts.IsActive = Dto.IsActive;
            await _discountsRepo.AddAsync(Discounts, cancellationToken);
            await _UnitOfWork.SaveChangesAsync(cancellationToken);
        }
        public async Task UpdateAddDiscount(int Id, DiscountUpdateDto Dto, CancellationToken cancellationToken = default)
        {
            Models.Discount.Discounts Discounts = await _discountsRepo.GetByIdAsync(Id, cancellationToken);
            // Exist slug
            var item = await _discountsRepo.Unique(Dto.Slug, cancellationToken);
            // يتم فحص اذا كان ال slug موجود في اي منتج في الجدول ولا لاء عدا المنتج نفسو
            if (item != null)
            {
                if (item.Id != Id)
                    throw new WrongException($"Slug Is Already Exist , Discount {item.Name}");
            }
            Discounts.Name = Dto.Name;
            Discounts.DiscountTypeId = Dto.DiscountTypeId;

            if(Dto.FileImage != null)
            {
                await _FileService.DeleteFile(Discounts.DiscountImage);
                string newpath = await _FileService.SaveImagesAsync(Dto.FileImage, "discount");
                Discounts.DiscountImage = newpath;
            }
            Discounts.Slug = Dto.Slug;
            Discounts.StartDate = Dto.StartDate;
            Discounts.EndDate = Dto.EndDate;
            Discounts.IsActive = Dto.IsActive;
            _discountsRepo.Update(Discounts);
            await _UnitOfWork.SaveChangesAsync(cancellationToken);
        }
        public async Task<AuthResult<Models.Discount.Discounts>> DeleteDiscount(
            int Id,
            CancellationToken cancellationToken = default)
        {
            Models.Discount.Discounts? Discounts = new Models.Discount.Discounts();
            Discounts = await _discountsRepo.GetByIdAsync(Id, cancellationToken);

            if (Discounts == null)
                throw new NotFoundException("This Discount Is Not Found!");

            bool Exist = false;
            Exist = await _ProductsRepository.ExistsAsync(x => x.DiscountId == Discounts.Id, cancellationToken);
            if (Exist)
            {
                return AuthResult<Models.Discount.Discounts>.Fail("this discount is connected to product, Remove Product or Remove Discount from Product!");
            }
            Exist = await _OrdereDetailsRepository.ExistsAsync(x => x.DiscountId == Discounts.Id, cancellationToken);
            if (Exist)
            {
                return AuthResult<Models.Discount.Discounts>.Fail("this discount is connected to Order, Remove Order or Remove Discount from Order!");
            }
            Exist = await _DiscountRulesRepo.ExistsAsync(x => x.DiscountId == Discounts.Id, cancellationToken);
            if (Exist)
            {
                return AuthResult<Models.Discount.Discounts>.Fail("this discount is connected to DiscountRules, Remove Order or Remove Discount from DiscountRules!");
            }
            if(!Exist)
            {
                await _FileService.DeleteFile(Discounts.DiscountImage);
                _discountsRepo.Delete(Discounts);
                await _UnitOfWork.SaveChangesAsync(cancellationToken);
            }
            Discounts = null;
            return AuthResult<Models.Discount.Discounts>.Success(Discounts);
        }
        // Discount Type
        public async Task<List<DiscountTypeDto>> GetDiscountType(CancellationToken cancellationToken = default)
        {
            var items = await Pagination.ReadAllPagesAsync(
                (page, size, ct) => _discountsTypeRepo.FindAsync(
                    page,
                    size,
                    s => s.IsActive == true,
                    ct),
                cancellationToken);
            return items.Select(s => new DiscountTypeDto
            {
                Id = s.Id,
                Name = s.Name,
                IsActive = s.IsActive,
            }).ToList();
        }
    }
}
