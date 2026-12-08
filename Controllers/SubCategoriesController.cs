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
        public async Task<IActionResult> GetAll()
        {
            var subCategories = await _subCategoryService.GetAllAsync();

            return Ok(subCategories);
        }

        // GET: api/SubCategories/active
        // For Customers
        [HttpGet("active")]
        [AllowAnonymous]
        public async Task<IActionResult> GetAllForUser()
        {
            var subCategories = await _subCategoryService.GetAllForUserAsync();

            return Ok(subCategories);
        }

        // GET: api/SubCategories/Details
        [HttpGet("Details")]
        [Authorize(Roles = "Administrator")]
        public async Task<IActionResult> Get(string slug)
        {
            var subCategory = await _subCategoryService.GetAsync(slug);

            return Ok(subCategory);
        }

        // POST: api/SubCategories
        // Admin Only
        [HttpPost]
        [Authorize(Roles = "Administrator")]
        public async Task<IActionResult> Add([FromBody] SubCategoryDto dto)
        {
            await _subCategoryService.AddAsync(dto);

            return Ok(new
            {
                Message = "SubCategory added successfully"
            });
        }

        // PUT: api/SubCategories/5
        // Admin Only
        [HttpPut("{id:int}")]
        [Authorize(Roles = "Administrator")]
        public async Task<IActionResult> Update(int id, [FromBody] SubCategoryDto dto)
        {
            await _subCategoryService.UpdateAsync(id, dto);

            return Ok(new
            {
                Message = "SubCategory updated successfully"
            });
        }

        // DELETE: api/SubCategories/5
        // Admin Only
        [HttpDelete("{id:int}")]
        [Authorize(Roles = "Administrator")]
        public async Task<IActionResult> Delete(int id)
        {
            await _subCategoryService.DeleteAsync(id);

            return Ok(new
            {
                Message = "SubCategory deleted successfully"
            });
        }
    }
}
