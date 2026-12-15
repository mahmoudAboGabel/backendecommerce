namespace CommerceShop.Infrastructure.Repositories.Products
{
    public class ProductsRepository : GenaricRepository<Models.Product.Product>,IProductsRepository
    {
        private readonly AppDbContext _context;

        public ProductsRepository(AppDbContext context) : base(context)
        {
            _context = context;
        }

        // Get Products With All Details
        public async Task<PagedResult<ProductDto>> GetProductsAllAsync(PaginationQuery page)
        {
            return await _context.Products
                .AsNoTracking()
                .OrderByDescending(p => p.CreatedAt).ThenBy(p => p.Id)
                .Select(p => new ProductDto
                {
                    Id = p.Id,
                    ProductName = p.Name,
                    Description = p.Description,
                    slug = p.Slug,
                    MainImage = p.Images
                        .Where(i => i.IsMain)
                        .Select(i => i.ImageUrl)
                        .FirstOrDefault(),
                    ImageUrl = p.Images.Select(i => i.ImageUrl).ToList(),
                    VedioUrl = p.Vedios.Select(i => i.VideoUrl).ToList(),
                    Price = p.Price,
                    PurchasePrice = p.PurchasePrice,
                    averageRating = p.productreview.Any() ? p.productreview.Average(r => (decimal)r.Rating) : 0,
                    reviewsCount = p.productreview.Count(),
                    IsActive = p.IsActive,
                    StockQuantity = p.StockQuantity,
                    CreatedAt = p.CreatedAt,

                    ColorName = p.Color.Name,
                    SizeName = p.Size.Name,
                    BrandName = p.Brand.Name,
                    CategoryName = p.Category.Name,
                    SubcategoryName = p.SubCategory.Name,
                    DiscountName = p.discount.Name
                })
                .ToPagedResultAsync(page);
        }
        public async Task<PagedResult<ProductDto>> GetActiveProductsAllAsync(PaginationQuery page)
        {
            return await _context.Products
                .Where(p => p.IsActive == true)
                .AsNoTracking()
                .OrderByDescending(p => p.CreatedAt).ThenBy(p => p.Id)
                .Select(p => new ProductDto
                {
                    Id = p.Id,
                    ProductName = p.Name,
                    Description = p.Description,
                    slug = p.Slug,
                    MainImage = p.Images
                        .Where(i => i.IsMain)
                        .Select(i => i.ImageUrl)
                        .FirstOrDefault(),
                    ImageUrl = p.Images.Select(i => i.ImageUrl).ToList(),
                    VedioUrl = p.Vedios.Select(i => i.VideoUrl).ToList(),
                    Price = p.Price,
                    averageRating = p.productreview.Any() ? p.productreview.Average(r => (decimal)r.Rating) : 0,
                    reviewsCount = p.productreview.Count(),
                    StockQuantity = p.StockQuantity,
                    CreatedAt = p.CreatedAt,
                    IsActive = p.IsActive,
                    ColorName = p.Color.Name,
                    SizeName = p.Size.Name,
                    BrandName = p.Brand.Name,
                    CategoryName = p.Category.Name,
                    SubcategoryName = p.SubCategory.Name,
                    DiscountName = p.discount.Name
                })
                .ToPagedResultAsync(page);
        }
        public async Task<ProductDto?> GetProdcutBySlug(string slug,CancellationToken cancellationToken)
        {
            return await _context.Products
            .Where(p => p.Slug == slug)
            .AsNoTracking()
            .Select(p => new ProductDto
            {
                Id = p.Id,
                ProductName = p.Name,
                Description = p.Description,
                slug = p.Slug,
                MainImage = p.Images
                    .Where(i => i.IsMain)
                    .Select(i => i.ImageUrl)
                    .FirstOrDefault(),
                ImageUrl = p.Images.Select(i => i.ImageUrl).ToList(),
                VedioUrl = p.Vedios.Select(i => i.VideoUrl).ToList(),
                Price = p.Price,
                PurchasePrice = p.PurchasePrice,
                averageRating = p.productreview.Any() ? p.productreview.Average(r => (decimal)r.Rating) : 0,
                reviewsCount = p.productreview.Count(),
                IsActive = p.IsActive,
                StockQuantity = p.StockQuantity,
                CreatedAt = p.CreatedAt,

                ColorName = p.Color.Name,
                SizeName = p.Size.Name,
                BrandName = p.Brand.Name,
                CategoryName = p.Category.Name,
                SubcategoryName = p.SubCategory.Name,
                DiscountName = p.discount.Name,
                DiscountId = p.DiscountId
            })
            .FirstOrDefaultAsync(cancellationToken);
        }
        public async Task<ProductDto?> GetProdcutById(int Id, CancellationToken cancellationToken)
        {
            return await _context.Products
            .Where(p => p.Id == Id)
            .AsNoTracking()
            .Select(p => new ProductDto
            {
                Id = p.Id,
                ProductName = p.Name,
                Description = p.Description,
                slug = p.Slug,
                MainImage = p.Images
                    .Where(i => i.IsMain)
                    .Select(i => i.ImageUrl)
                    .FirstOrDefault(),
                ImageUrl = p.Images.Select(i => i.ImageUrl).ToList(),
                VedioUrl = p.Vedios.Select(i => i.VideoUrl).ToList(),
                Price = p.Price,
                PurchasePrice = p.PurchasePrice,
                averageRating = p.productreview.Any() ? p.productreview.Average(r => (decimal)r.Rating) : 0,
                reviewsCount = p.productreview.Count(),
                IsActive = p.IsActive,
                StockQuantity = p.StockQuantity,
                CreatedAt = p.CreatedAt,

                ColorName = p.Color.Name,
                SizeName = p.Size.Name,
                BrandName = p.Brand.Name,
                CategoryName = p.Category.Name,
                SubcategoryName = p.SubCategory.Name,
                DiscountName = p.discount.Name,
                DiscountId = p.DiscountId
            })
            .FirstOrDefaultAsync(cancellationToken);
        }
        public async Task<ProductDto?> GetProdcutforUserById(string slug, CancellationToken cancellationToken)
        {
            return await _context.Products
            .Where(p => p.Slug == slug && p.IsActive == true)
            .AsNoTracking()
            .Select(p => new ProductDto
            {
                Id = p.Id,
                ProductName = p.Name,
                Description = p.Description,
                slug = p.Slug,
                MainImage = p.Images
                    .Where(i => i.IsMain)
                    .Select(i => i.ImageUrl)
                    .FirstOrDefault(),
                ImageUrl = p.Images.Select(i => i.ImageUrl).ToList(),
                VedioUrl = p.Vedios.Select(i => i.VideoUrl).ToList(),
                Price = p.Price,
                averageRating = p.productreview.Any() ? p.productreview.Average(r => (decimal)r.Rating) : 0,
                reviewsCount = p.productreview.Count(),
                StockQuantity = p.StockQuantity,
                CreatedAt = p.CreatedAt,
                IsActive = p.IsActive,
                ColorName = p.Color.Name,
                SizeName = p.Size.Name,
                BrandName = p.Brand.Name,
                CategoryName = p.Category.Name,
                SubcategoryName = p.SubCategory.Name,
                DiscountName = p.discount.Name,
                DiscountId = p.DiscountId
            })
            .FirstOrDefaultAsync(cancellationToken);
        }
        public async Task<Models.Product.Product?> ProductwithImagesandVideos(int Id, CancellationToken cancellationToken)
        {
            var product = await _context.Products
                .Include(p => p.Images)
                .Include(p => p.Vedios)
                .AsSplitQuery()
                .FirstOrDefaultAsync(p => p.Id == Id,cancellationToken);
            return product;
        }

        public async Task<List<TopRatedProductDto>> GetTopRatedAsync(
            decimal minAverageRating, 
            int top, 
            CancellationToken cancellationToken)
        {
            var minRating = (double)minAverageRating;

            return await _context.Products
                .AsNoTracking()
                .Where(p => p.IsActive && p.productreview.Any())
                .Select(p => new
                {
                    Product = p,
                    AverageRating = p.productreview.Average(r => (int)r.Rating),
                    ReviewsCount = p.productreview.Count()
                })
                .Where(x => x.AverageRating >= minRating)
                .OrderByDescending(x => x.AverageRating)
                .ThenByDescending(x => x.ReviewsCount)
                .Take(top)
                .Select(x => new TopRatedProductDto
                {
                    productname = x.Product.Name,
                    Description = x.Product.Description ?? string.Empty,
                    MainImage = x.Product.Images
                        .Where(i => i.IsMain)
                        .Select(i => i.ImageUrl)
                        .FirstOrDefault(),
                    StockQuantity = x.Product.StockQuantity,
                    Price = x.Product.Price,
                    AverageRating = (decimal)x.AverageRating,
                    ReviewsCount = x.ReviewsCount
                })
                .ToListAsync(cancellationToken);
        }
        public async Task<List<ProductDto>> GetLowProduct(CancellationToken cancellationToken)
        {
            return await _context.Products.Where(x => x.StockQuantity <= 10).Select(p => new ProductDto
            {
                Id = p.Id,
                ProductName = p.Name,
                Description = p.Description,
                MainImage = p.Images.Where(s => s.IsMain).Select(m => m.ImageUrl).FirstOrDefault(),
                StockQuantity = p.StockQuantity,
                IsActive = p.IsActive
            }).ToListAsync(cancellationToken);
        }
    }
}
