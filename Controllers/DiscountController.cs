namespace CommerceShop.Controllers
{
    [Route("api/[controller]")]

    [ApiController]
    public class DiscountController : ControllerBase
    {
        private readonly IDiscountService _discountService;
        private readonly IDiscountRulesService _discountrulesService;

        public DiscountController(
            IDiscountService discountService,
            IDiscountRulesService discountRulesService)
        {
            _discountService = discountService;
            _discountrulesService = discountRulesService;
        }

        // GET: https://localhost:7227/api/Discount
        [HttpGet]
        [Authorize(Roles = "Administrator")]
        public async Task<IActionResult> GetAll(
            [FromQuery] int pageNumber = 1,
            [FromQuery] int pageSize = 10,
            CancellationToken cancellationToken = default)
        {
            var discounts = await _discountService.GetAllAsync(pageNumber, pageSize, cancellationToken);

            return Ok(discounts);
        }
        [HttpGet("Active")]
        [AllowAnonymous]
        public async Task<IActionResult> GetAllActive(
            [FromQuery] int pageNumber = 1,
            [FromQuery] int pageSize = 10,
            CancellationToken cancellationToken = default)
        {
            var discounts = await _discountService.GetAllACtiveAsync(pageNumber, pageSize, cancellationToken);

            return Ok(discounts);
        }
        // GET: https://localhost:7227/api/Discount/Rules
        [HttpGet("Rules")]
        [Authorize(Roles = "Administrator")]
        public async Task<IActionResult> GetAllRules(
            [FromQuery] int pageNumber = 1,
            [FromQuery] int pageSize = 10,
            CancellationToken cancellationToken = default)
        {
            var discounts = await _discountrulesService.GetAllAsync(pageNumber, pageSize, cancellationToken);

            return Ok(discounts);
        }
        // POST: api/Discount
        [HttpPost]
        [Authorize(Roles = "Administrator")]
        public async Task<IActionResult> AddDiscount(
            [FromForm] DiscountDto dto,
            CancellationToken cancellationToken = default)
        {
            await _discountService.AddDiscount(dto, cancellationToken);

            return Ok(new
            {
                message = "Discount Added Successfully"
            });
        }
        // POST: api/Discount/Rules
        [HttpPost("Rules")]
        [Authorize(Roles = "Administrator")]
        public async Task<IActionResult> AddDiscountRules(
            DiscountRuleDto dto,
            CancellationToken cancellationToken = default)
        {
            await _discountrulesService.AddDiscount(dto, cancellationToken);

            return Ok(new
            {
                message = "Discount Rules Added Successfully"
            });
        }
        // PUT: api/Discount/5
        [HttpPut("{id:int}")]
        [Authorize(Roles = "Administrator")]
        public async Task<IActionResult> UpdateDiscount(
            int id,
            [FromForm] DiscountUpdateDto dto,
            CancellationToken cancellationToken = default)
        {
            await _discountService.UpdateAddDiscount(id, dto, cancellationToken);

            return Ok(new
            {
                message = "Discount Updated Successfully"
            });
        }
        // PUT: api/Discount/Rules/5
        [HttpPut("Rules/{id:int}")]
        [Authorize(Roles = "Administrator")]
        public async Task<IActionResult> UpdateDiscountRules(
            int id,
             DiscountRuleDto dto,
             CancellationToken cancellationToken = default)
        {
            await _discountrulesService.UpdateAddDiscount(id, dto, cancellationToken);

            return Ok(new
            {
                message = "Discount Rules Updated Successfully"
            });
        }
        // DELETE: api/Discount/5
        [HttpDelete("{id:int}")]
        [Authorize(Roles = "Administrator")]
        public async Task<IActionResult> DeleteDiscount(int id, CancellationToken cancellationToken = default)
        {
            var result = await _discountService.DeleteDiscount(id, cancellationToken);

            if (!result.IsSuccess)
                return BadRequest(new
                {
                    message = result.ErrorMessage
                });

            return Ok(new
            {
                message = "Discount Deleted Successfully"
            });
        }
        // DELETE: api/Discount/Rules/5
        [HttpDelete("Rules/{id:int}")]
        [Authorize(Roles = "Administrator")]
        public async Task<IActionResult> DeleteDiscountRules(int id, CancellationToken cancellationToken = default)
        {
            await _discountrulesService.DeleteDiscount(id, cancellationToken);

            return Ok(new
            {
                message = "Discount Rules Deleted Successfully"
            });
        }

        // get discount type
        [HttpGet("GetDiscountType")]
        public async Task<IActionResult> GetDiscountTypeAll(CancellationToken cancellationToken = default)
        {
            var discounttype = await _discountService.GetDiscountType(cancellationToken);

            return Ok(discounttype);
        }
    }
}
