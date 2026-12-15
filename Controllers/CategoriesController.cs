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
        [OutputCache(PolicyName = "ProductsExportPolicy")]
        public async Task<IActionResult> GetAllforuser(CancellationToken cancellationToken = default)
        {
            var categories = await _categoryService.GetAllForUserAsync(cancellationToken);

            return Ok(categories);
        }
        // GET: api/Categories
        // Admin Only
        [HttpGet]
        [Authorize(Roles = "Administrator")]
        [OutputCache(PolicyName = "ProductsExportPolicy")]
        public async Task<IActionResult> GetAll(CancellationToken cancellationToken = default)
        {
            var categories = await _categoryService.GetAllAsync(cancellationToken);

            return Ok(categories);
        }

        // GET: api/Categories/[slug]
        [HttpGet("Details")]
        [Authorize(Roles = "Administrator")]
        [OutputCache(PolicyName = "ProductsExportPolicy")]
        public async Task<IActionResult> Get(string slug)
        {
            var category = await _categoryService.GetAsync(slug);

            return Ok(category);
        }

        // POST: api/Categories
        // Admin Only
        [HttpPost]
        [Authorize(Roles = "Administrator")]
        public async Task<IActionResult> Add(CategoryDto dto)
        {
            await _categoryService.AddAsync(dto);

            return Ok(new
            {
                Message = "Category added successfully"
            });
        }

        // PUT: api/Categories/5
        // Admin Only
        [HttpPut("{id:int}")]
        [Authorize(Roles = "Administrator")]
        public async Task<IActionResult> Update(int id, CategoryDto dto)
        {
            await _categoryService.UpdateAsync(id, dto);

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
