namespace CommerceShop.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(Roles = "Administrator")]
    public class SizesController : ControllerBase
    {
        private readonly ISizeService _sizeService;

        public SizesController(ISizeService sizeService)
        {
            _sizeService = sizeService;
        }

        // GET: api/Sizes
        // Admin Only
        [HttpGet]
        public async Task<IActionResult> GetAll(CancellationToken cancellationToken = default)
        {
            var sizes = await _sizeService.GetAllAsync(cancellationToken);

            return Ok(sizes);
        }

        // GET: api/Sizes/5
        [HttpGet("{id:int}")]
        public async Task<IActionResult> Get(int id)
        {
            var size = await _sizeService.GetAsync(id);

            return Ok(size);
        }

        // POST: api/Sizes
        // Admin Only
        [HttpPost]
        public async Task<IActionResult> Add([FromBody] SizeDto dto)
        {
            await _sizeService.AddAsync(dto);
            return Ok(new
            {
                Message = "Size added successfully"
            });
        }

        // PUT: api/Sizes/5
        // Admin Only
        [HttpPut("{id:int}")]
        public async Task<IActionResult> Update(int id, [FromBody] SizeDto dto)
        {
            await _sizeService.UpdateAsync(id, dto);

            return Ok(new
            {
                Message = "Size updated successfully"
            });
        }

        // DELETE: api/Sizes/5
        // Admin Only
        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int id, CancellationToken cancellationToken = default)
        {
            await _sizeService.DeleteAsync(id, cancellationToken);

            return Ok(new
            {
                Message = "Size deleted successfully"
            });
        }
    }
}
