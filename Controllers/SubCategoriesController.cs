namespace CommerceShop.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class SubCategoriesController : ControllerBase
    {
        private readonly ISubCategoryService _subCategoryService;

        public SubCategoriesController(ISubCategoryService subCategoryService)
        {
            _subCategoryService = subCategoryService;
        }

        // GET: api/SubCategories
        // Admin Only
        [HttpGet]
        [Authorize(Roles = "Administrator")]
        public async Task<IActionResult> GetAll(
            [FromQuery] int pageNumber = 1,
            [FromQuery] int pageSize = 10,
            CancellationToken cancellationToken = default)
        {
            var subCategories = await _subCategoryService.GetAllAsync(pageNumber, pageSize, cancellationToken);

            return Ok(subCategories);
        }

        // GET: api/SubCategories/active
        // For Customers
        [HttpGet("active")]
        [AllowAnonymous]
        public async Task<IActionResult> GetAllForUser(
            [FromQuery] int pageNumber = 1,
            [FromQuery] int pageSize = 10,
            CancellationToken cancellationToken = default)
        {
            var subCategories = await _subCategoryService.GetAllForUserAsync(pageNumber, pageSize, cancellationToken);

            return Ok(subCategories);
        }

        // GET: api/SubCategories/Details
        [HttpGet("Details")]
        [Authorize(Roles = "Administrator")]
        public async Task<IActionResult> Get(string slug, CancellationToken cancellationToken = default)
        {
            var subCategory = await _subCategoryService.GetAsync(slug, cancellationToken);

            return Ok(subCategory);
        }

        // POST: api/SubCategories
        // Admin Only
        [HttpPost]
        [Authorize(Roles = "Administrator")]
        public async Task<IActionResult> Add([FromBody] SubCategoryDto dto, CancellationToken cancellationToken = default)
        {
            await _subCategoryService.AddAsync(dto, cancellationToken);

            return Ok(new
            {
                Message = "SubCategory added successfully"
            });
        }

        // PUT: api/SubCategories/5
        // Admin Only
        [HttpPut("{id:int}")]
        [Authorize(Roles = "Administrator")]
        public async Task<IActionResult> Update(int id, SubCategoryDto dto, CancellationToken cancellationToken = default)
        {
            await _subCategoryService.UpdateAsync(id, dto, cancellationToken);

            return Ok(new
            {
                Message = "SubCategory updated successfully"
            });
        }
        // DELETE: api/SubCategories/5
        // Admin Only
        [HttpDelete("{id:int}")]
        [Authorize(Roles = "Administrator")]
        public async Task<IActionResult> Delete(int id, CancellationToken cancellationToken = default)
        {
            await _subCategoryService.DeleteAsync(id, cancellationToken: cancellationToken);

            return Ok(new
            {
                Message = "SubCategory deleted successfully"
            });
        }
    }
}
