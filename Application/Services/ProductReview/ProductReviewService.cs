namespace CommerceShop.Application.Services.ProductReview
{
    public class ProductReviewService : IProductReviewService
    {
        private readonly IProductReviewRepository _productReviewRepository;
        private readonly IProductsRepository _ProductsRepository;
        private readonly IUserRepository _UserRepository;
        private readonly IUnitOfWork _UnitOfWork;

        public ProductReviewService(
            IProductReviewRepository productReviewRepository,
            IProductsRepository productsRepository,
            IUserRepository userRepository,
            IUnitOfWork unitOfWork)
        {
            _productReviewRepository = productReviewRepository;
            _ProductsRepository = productsRepository;
            _UserRepository = userRepository;
            _UnitOfWork = unitOfWork;
        }

        // 1- Add Review
        public async Task AddReviewAsync(
            CreateProductReviewDto dto,
            string userId)
        {
            // Check Product
            var product = await _ProductsRepository.GetByIdAsync(dto.ProductId);

            if (product is null)
                throw new NotFoundException("Product not found");

            // Check User
            var user = await _UserRepository.GetByExpretionAsync(u => u.Id == userId.Trim());

            if (user is null)
                throw new NotFoundException("User not found");

            // Check if user already reviewed this product
            // GetUserProductReview
            var existingReview =
                await _productReviewRepository.GetByExpretionAsync(
                    p => p.ProductId == dto.ProductId &&
                    p.ApplicationUserID == userId);

            if (existingReview is not null)
                throw new Exception("You have already reviewed this product");

            var review = new Models.Product.ProductReview
            {
                Rating = dto.Rating,
                Comment = dto.Comment,
                ProductId = dto.ProductId,
                ApplicationUserID = userId,
                CreatedAt = DateTime.UtcNow
            };

            await _productReviewRepository.AddAsync(review);

            await _UnitOfWork.SaveChangesAsync();
        }

        // 2- Get Product Reviews (Customer)
        public async Task<PagedResult<ProductReviewDto>> GetProductReviewsAsync(int productId, PaginationQuery page)
        {
            var product = await _ProductsRepository.GetByIdAsync(productId);

            if (product is null)
                throw new NotFoundException("Product not found");

            // return productreview chat gpt using iclude
            var reviews =
                await _productReviewRepository.GetProductReviewsAsync(productId,page);

            return reviews.Map(r => new ProductReviewDto
            {
                Id = r.Id,
                Rating = r.Rating,
                Comment = r.Comment,
                ProductId = r.ProductId,
                ProductName = r.Product?.Name,
                UserName = r.ApplicationUser?.FullName,
                ProfileImage = r.ApplicationUser?.ProfileImage,
                CreatedAt = r.CreatedAt
            });
        }

        // 3- Update Review
        public async Task UpdateReviewAsync(
            int reviewId,
            UpdateProductReviewDto dto,
            string userId)
        {
            var review =
                await _productReviewRepository.GetByIdAsync(reviewId);

            if (review is null)
                throw new NotFoundException("Review not found");

            // Ensure that the review belongs to the current user
            if (review.ApplicationUserID != userId)
                throw new UnauthorizedAccessException(
                    "You cannot update another user's review");

            review.Rating = dto.Rating;
            review.Comment = dto.Comment;

            _productReviewRepository.Update(review);

            await _UnitOfWork.SaveChangesAsync();
        }

        // 4- Delete Review (Customer)
        public async Task DeleteReviewAsync(int reviewId, string userId)
        {
            var review =
                await _productReviewRepository.GetByIdAsync(reviewId);

            if (review is null)
                throw new NotFoundException("Review not found");

            if (review.ApplicationUserID != userId)
                throw new UnauthorizedAccessException(
                    "You cannot delete another user's review");

            _productReviewRepository.Delete(review);

            await _UnitOfWork.SaveChangesAsync();
        }

        // 5- Get All Reviews (Admin)
        public async Task<PagedResult<AdminProductReviewDto>> GetAllReviewsForAdminAsync(PaginationQuery page)
        {
            var reviews =
                await _productReviewRepository.GetAllReviewsAsync(page);

            return reviews.Map(r => new AdminProductReviewDto
            {
                Id = r.Id,
                Rating = r.Rating,
                Comment = r.Comment,
                ProductId = r.ProductId,
                ProductName = r.Product?.Name,
                UserName = r.ApplicationUser?.FullName,
                ProfileImage = r.ApplicationUser?.ProfileImage,
                CreatedAt = r.CreatedAt,

                // Admin Only
                ApplicationUserID = r.ApplicationUserID,
                Email = r.ApplicationUser?.Email,
                PhoneNumber = r.ApplicationUser?.PhoneNumber
            });
        }

        // 6- Admin Delete Review
        public async Task DeleteReviewByAdminAsync(int reviewId)
        {
            var review =
                await _productReviewRepository.GetByIdAsync(reviewId);

            if (review is null)
                throw new NotFoundException("Review not found");

            _productReviewRepository.Delete(review);

            await _UnitOfWork.SaveChangesAsync();
        }
    }
}
