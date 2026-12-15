namespace CommerceShop.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BrandsController : ControllerBase
    {
        private readonly IBrandService _brandService;

        public BrandsController(IBrandService brandService)
        {
            _brandService = brandService;
        }

        // GET: api/Brands
        // Admin Only
        [HttpGet]
        [Authorize(Roles = "Administrator")]
        [OutputCache(PolicyName = "ProductsExportPolicy")]
        public async Task<IActionResult> GetAll(
            CancellationToken cancellationToken = default)
        {
            var brands = await _brandService.GetAllAsync(cancellationToken);

            return Ok(brands);
        }

        // GET: api/Brands/active
        // For Customers
        [HttpGet("active")]
        [AllowAnonymous]
        [OutputCache(PolicyName = "ProductsExportPolicy")]
        public async Task<IActionResult> GetActiveAll(
            CancellationToken cancellationToken = default)
        {
            var brands = await _brandService.GetActiveAllAsync(cancellationToken);

            return Ok(brands);
        }

        // GET: api/Brands/Details
        [HttpGet("Details")]
        [Authorize(Roles = "Administrator")]
        [OutputCache(PolicyName = "ProductsExportPolicy")]
        public async Task<IActionResult> Get(string slug)
        {
            var brand = await _brandService.GetAsync(slug);

            return Ok(brand);
        }

        // POST: api/Brands
        // Admin Only
        [HttpPost]
        [Authorize(Roles = "Administrator")]
        [Consumes("multipart/form-data")]
        public async Task<IActionResult> Add([FromForm] BrandDto dto)
        {
            await _brandService.AddAsync(dto);

            return Ok(new
            {
                Message = "Brand added successfully"
            });
        }

        // PUT: api/Brands/5
        // Admin Only
        [HttpPut("{id:int}")]
        [Authorize(Roles = "Administrator")]
        [Consumes("multipart/form-data")]
        public async Task<IActionResult> Update(int id, [FromForm] BrandDto dto)
        {
            await _brandService.UpdateAsync(id, dto);

            return Ok(new
            {
                Message = "Brand updated successfully"
            });
        }
        [HttpPut("UpdateState/{id:int}")]
        [Authorize(Roles = "Administrator")]
        public async Task<IActionResult> UpdateState(int id, bool IsActive = true)
        {
            await _brandService.UpdateStateAsync(id, IsActive);

            return Ok(new
            {
                Message = "Brand updated Active successfully"
            });
        }
        // DELETE: api/Brands/5
        // Admin Only
        [HttpDelete("{id:int}")]
        [Authorize(Roles = "Administrator")]
        public async Task<IActionResult> Delete(int id, CancellationToken cancellationToken = default)
        {
            await _brandService.DeleteAsync(id, cancellationToken);

            return Ok(new
            {
                Message = "Brand deleted successfully"
            });
        }
    }
}
