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
        public async Task<IActionResult> GetAll(
            [FromQuery] int pageNumber = 1,
            [FromQuery] int pageSize = 10,
            CancellationToken cancellationToken = default)
        {
            var colors = await _colorService.GetAllAsync(pageNumber, pageSize, cancellationToken);

            return Ok(colors);
        }

        // GET: api/Colors/5
        [HttpGet("{id:int}")]
        public async Task<IActionResult> Get(int id, CancellationToken cancellationToken = default)
        {
            var color = await _colorService.GetAsync(id, cancellationToken);

            return Ok(color);
        }

        // POST: api/Colors
        // Admin Only
        [HttpPost]
        public async Task<IActionResult> Add([FromBody] ColorDto dto, CancellationToken cancellationToken = default)
        {
            await _colorService.AddAsync(dto, cancellationToken);

            return Ok(new
            {
                Message = "Color added successfully"
            });
        }

        // PUT: api/Colors/5
        // Admin Only
        [HttpPut("{id:int}")]
        public async Task<IActionResult> Update(int id, [FromBody] ColorDto dto, CancellationToken cancellationToken = default)
        {
            await _colorService.UpdateAsync(id, dto, cancellationToken);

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
