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
        public async Task<IActionResult> GetAll(
            [FromQuery] int pageNumber = 1,
            [FromQuery] int pageSize = 10,
            CancellationToken cancellationToken = default)
        {
            var brands = await _brandService.GetAllAsync(pageNumber, pageSize, cancellationToken);

            return Ok(brands);
        }

        // GET: api/Brands/active
        // For Customers
        [HttpGet("active")]
        [AllowAnonymous]
        public async Task<IActionResult> GetActiveAll(
            [FromQuery] int pageNumber = 1,
            [FromQuery] int pageSize = 10,
            CancellationToken cancellationToken = default)
        {
            var brands = await _brandService.GetActiveAllAsync(pageNumber, pageSize, cancellationToken);

            return Ok(brands);
        }

        // GET: api/Brands/Details
        [HttpGet("Details")]
        [Authorize(Roles = "Administrator")]
        public async Task<IActionResult> Get(string slug, CancellationToken cancellationToken = default)
        {
            var brand = await _brandService.GetAsync(slug, cancellationToken);

            return Ok(brand);
        }

        // POST: api/Brands
        // Admin Only
        [HttpPost]
        [Authorize(Roles = "Administrator")]
        [Consumes("multipart/form-data")]
        public async Task<IActionResult> Add([FromForm] BrandDto dto, CancellationToken cancellationToken = default)
        {
            await _brandService.AddAsync(dto, cancellationToken);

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
        public async Task<IActionResult> Update(int id, [FromForm] BrandDto dto, CancellationToken cancellationToken = default)
        {
            await _brandService.UpdateAsync(id, dto, cancellationToken);

            return Ok(new
            {
                Message = "Brand updated successfully"
            });
        }
        [HttpPut("UpdateState/{id:int}")]
        [Authorize(Roles = "Administrator")]
        public async Task<IActionResult> UpdateState(int id, bool IsActive = true, CancellationToken cancellationToken = default)
        {
            await _brandService.UpdateStateAsync(id, IsActive, cancellationToken);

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
