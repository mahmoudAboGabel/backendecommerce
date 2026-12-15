namespace CommerceShop.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductReviewController : ControllerBase
    {
        private readonly IProductReviewService _productReviewService;

        public ProductReviewController(
            IProductReviewService productReviewService)
        {
            _productReviewService = productReviewService;
        }
        //  https://localhost:7227/api/ProductReview
        // Add Review
        [Authorize]
        [HttpPost]
        public async Task<IActionResult> AddReview(
            [FromBody] CreateProductReviewDto dto)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            if (userId is null)
                return Unauthorized();

            await _productReviewService.AddReviewAsync(dto, userId);

            return Ok(new
            {
                Message = "Review added successfully"
            });
        }

        // Get Product Reviews (Public)
        [AllowAnonymous]
        [HttpGet("Product/{productId:int}")]
        public async Task<IActionResult> GetProductReviews(int productId, [FromQuery] PaginationQuery page)
            => Ok(await _productReviewService.GetProductReviewsAsync(productId, page));

        // Update Review
        [Authorize]
        [HttpPut("{reviewId:int}")]
        public async Task<IActionResult> UpdateReview(
            int reviewId,
            [FromBody] UpdateProductReviewDto dto)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            if (userId is null)
                return Unauthorized();

            await _productReviewService.UpdateReviewAsync(
                reviewId, dto, userId);

            return Ok(new
            {
                Message = "Review updated successfully"
            });
        }

        // Delete Review (Customer)
        [Authorize]
        [HttpDelete("{reviewId:int}")]
        public async Task<IActionResult> DeleteReview(int reviewId)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            if (userId is null)
                return Unauthorized();

            await _productReviewService.DeleteReviewAsync(reviewId, userId);

            return Ok(new
            {
                Message = "Review deleted successfully"
            });
        }

        // Admin: Get All Reviews
        [Authorize(Roles = "Administrator")]
        [HttpGet("Admin/All")]
        public async Task<IActionResult> GetAllReviewsForAdmin([FromQuery] PaginationQuery page)
            => Ok(await _productReviewService.GetAllReviewsForAdminAsync(page));

        // Admin: Delete Any Review
        [Authorize(Roles = "Administrator")]
        [HttpDelete("Admin/{reviewId:int}")]
        public async Task<IActionResult> AdminDeleteReview(int reviewId)
        {
            await _productReviewService.DeleteReviewByAdminAsync(reviewId);

            return Ok(new
            {
                Message = "Review deleted successfully"
            });
        }
    }
}
