namespace CommerceShop.Infrastructure.Repositories.ProductReview
{
    public class ProductReviewRepository : GenaricRepository<Models.Product.ProductReview> , IProductReviewRepository
    {
        private readonly AppDbContext _context;
        public ProductReviewRepository(AppDbContext context) : base(context)
        {
            _context = context;
        }

        public async Task<Models.Product.ProductReview?> GetByIdWithDetailsAsync(int id)
        {
            return await _context.ProductReviews
                .Include(r => r.Product)
                .Include(r => r.ApplicationUser)
                .FirstOrDefaultAsync(r => r.Id == id);
        }

        public async Task<IEnumerable<Models.Product.ProductReview>> GetProductReviewsAsync(
            int productId)
        {
            return await _context.ProductReviews
                .Where(r => r.ProductId == productId)
                .Include(r => r.ApplicationUser)
                .Include(r => r.Product)
                .OrderByDescending(r => r.CreatedAt)
                .ToListAsync();
        }

        public async Task<IEnumerable<Models.Product.ProductReview>> GetAllReviewsAsync()
        {
            return await _context.ProductReviews
                .Include(r => r.ApplicationUser)
                .Include(r => r.Product)
                .OrderByDescending(r => r.CreatedAt)
                .ToListAsync();
        }
    }
}
