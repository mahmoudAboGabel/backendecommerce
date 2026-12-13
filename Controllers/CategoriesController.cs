namespace CommerceShop.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CategoriesController : ControllerBase
    {
        private readonly ICategoryService _categoryService;

        public CategoriesController(ICategoryService categoryService)
        {
            _categoryService = categoryService;
        }
        [AllowAnonymous]
        [HttpGet("Active")]
        public async Task<IActionResult> GetAllforuser(
            [FromQuery] int pageNumber = 1,
            [FromQuery] int pageSize = 10,
            CancellationToken cancellationToken = default)
        {
            var categories = await _categoryService.GetAllForUserAsync(pageNumber, pageSize, cancellationToken);

            return Ok(categories);
        }
        // GET: api/Categories
        // Admin Only
        [HttpGet]
        [Authorize(Roles = "Administrator")]
        public async Task<IActionResult> GetAll(
            [FromQuery] int pageNumber = 1,
            [FromQuery] int pageSize = 10,
            CancellationToken cancellationToken = default)
        {
            var categories = await _categoryService.GetAllAsync(pageNumber, pageSize, cancellationToken);

            return Ok(categories);
        }

        // GET: api/Categories/5
        [HttpGet("{id:int}")]
        [Authorize(Roles = "Administrator")]
        public async Task<IActionResult> Get(string slug, CancellationToken cancellationToken = default)
        {
            var category = await _categoryService.GetAsync(slug, cancellationToken);

            return Ok(category);
        }

        // POST: api/Categories
        // Admin Only
        [HttpPost]
        [Authorize(Roles = "Administrator")]
        public async Task<IActionResult> Add(CategoryDto dto, CancellationToken cancellationToken = default)
        {
            await _categoryService.AddAsync(dto, cancellationToken);

            return Ok(new
            {
                Message = "Category added successfully"
            });
        }

        // PUT: api/Categories/5
        // Admin Only
        [HttpPut("{id:int}")]
        [Authorize(Roles = "Administrator")]
        public async Task<IActionResult> Update(int id, CategoryDto dto, CancellationToken cancellationToken = default)
        {
            await _categoryService.UpdateAsync(id, dto, cancellationToken);

            return Ok(new
            {
                Message = "Category updated successfully"
            });
        }

        // DELETE: api/Categories/5
        // Admin Only
        [HttpDelete]
        [Authorize(Roles = "Administrator")]
        public async Task<IActionResult> Delete(int Id,
            bool ExistProduct = false,
            bool ExistSubCategory = false,
            bool ExistdeleteSubcat = false,
            CancellationToken cancellationToken = default)
        {
            await _categoryService.DeleteAsync(Id, ExistProduct, ExistSubCategory, ExistdeleteSubcat, cancellationToken);

            return Ok(new
            {
                Message = "Category deleted successfully"
            });
        }
    }
}
