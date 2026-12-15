namespace CommerceShop.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CitiesController : ControllerBase
    {
        private readonly ICitieService _citieService;
        public CitiesController(
            ICitieService citieService)
        {
            _citieService = citieService;
        }

        // GET: https://localhost:7227/api/cities
        [HttpGet]
        [OutputCache(PolicyName = "ProductsExportPolicy")]
        public async Task<ActionResult<IEnumerable<CitieDto>>> GetAll()
        {
            var cities = await _citieService.GetAllCitiesAsync();
            return Ok(cities);
        }

        // GET: api/cities/{id}
        [HttpGet("{id:int}")]
        [Authorize(Roles = "Administrator")]
        [OutputCache(PolicyName = "ProductsExportPolicy")]
        public async Task<ActionResult<CitieDto>> GetById(int id)
        {
            var city = await _citieService.GetByIdAsync(id);
            if (city is null)
                return NotFound(new { message = $"City with ID {id} was not found." });

            return Ok(city);
        }

        // POST: api/cities
        [HttpPost]
        [Authorize(Roles = "Administrator")]
        public async Task<ActionResult> Create([FromBody] CitieDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            await _citieService.CreateAsync(dto);
            return StatusCode(StatusCodes.Status201Created, new
            {
                message = "City created successfully.",
                data = dto
            });
        }

        // PUT: api/cities/{id}
        [HttpPut("{id:int}")]
        [Authorize(Roles = "Administrator")]
        public async Task<IActionResult> Update(int id, [FromBody] CitieDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var updated = await _citieService.UpdateAsync(id, dto);
            if (!updated)
                return NotFound(new { message = $"City with ID {id} was not found." });

            return NoContent(); // أو Ok(new { message = "City updated successfully." })
        }

        // DELETE: api/cities/{id}
        [HttpDelete("{id:int}")]
        [Authorize(Roles = "Administrator")]
        public async Task<IActionResult> Delete(int id, bool Exist = false, CancellationToken cancellationToken = default)
        {
            var deleted = await _citieService.DeleteAsync(id, Exist, cancellationToken);
            if (!deleted)
                return NotFound(new { message = $"City with ID {id} was not found." });

            return NoContent(); // أو Ok(new { message = "City deleted successfully." })
        }
    }
}