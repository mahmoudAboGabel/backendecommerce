namespace CommerceShop.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(Roles = "Administrator")]
    public class ColorsController : ControllerBase
    {
        private readonly IColorService _colorService;

        public ColorsController(IColorService colorService)
        {
            _colorService = colorService;
        }

        // GET: api/Colors
        // Admin Only
        [HttpGet]
        [OutputCache(PolicyName = "ProductsExportPolicy")]
        public async Task<IActionResult> GetAll(CancellationToken cancellationToken = default)
        {
            var colors = await _colorService.GetAllAsync(cancellationToken);

            return Ok(colors);
        }

        // GET: api/Colors/5
        [HttpGet("{id:int}")]
        [OutputCache(PolicyName = "ProductsExportPolicy")]
        public async Task<IActionResult> Get(int id)
        {
            var color = await _colorService.GetAsync(id);

            return Ok(color);
        }

        // POST: api/Colors
        // Admin Only
        [HttpPost]
        public async Task<IActionResult> Add([FromBody] ColorDto dto)
        {
            await _colorService.AddAsync(dto);

            return Ok(new
            {
                Message = "Color added successfully"
            });
        }

        // PUT: api/Colors/5
        // Admin Only
        [HttpPut("{id:int}")]
        public async Task<IActionResult> Update(int id, [FromBody] ColorDto dto)
        {
            await _colorService.UpdateAsync(id, dto);

            return Ok(new
            {
                Message = "Color updated successfully"
            });
        }

        // DELETE: api/Colors/5
        // Admin Only
        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int id, CancellationToken cancellationToken = default)
        {
            await _colorService.DeleteAsync(id, cancellationToken);

            return Ok(new
            {
                Message = "Color deleted successfully"
            });
        }
    }
}
