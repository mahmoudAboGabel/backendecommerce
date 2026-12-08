namespace CommerceShop.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class OrdereController : ControllerBase
    {
        private readonly IOrdereService _ordereService;
        public OrdereController(IOrdereService ordereService)
        {
            _ordereService = ordereService;
        }
        [HttpGet("GetProductFree")]
        public async Task<IActionResult> GetProductFree(int productId, int giftQuantity)
        {
            return Ok(await _ordereService.GetProductFree(productId, giftQuantity));
        }
        [HttpPost]
        public async Task<IActionResult> CheckProduct(ShoppingCartDto dto)
        {
            return Ok(await _ordereService.CheckProduct(dto));
        }

        [HttpPost("CartOrder")]
        public async Task<IActionResult> CartOrder(List<ShoppingCartDto> dto)
        {
            return Ok(await _ordereService.CartOrder(dto));
        }

        [HttpPost("CheckOut")]
        [Authorize]
        public async Task<IActionResult> CheckOut(CheckOutDto dto)
        {
            dto.ApplicationUserID = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            return Ok(await _ordereService.CheckOut(dto));
        }
        [HttpPost("Confirm")]
        [Authorize]
        public async Task<IActionResult> ConfirmCheckOut(CheckOutDto dto)
        {
            dto.ApplicationUserID = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            return Ok(await _ordereService.ConfirmCheckOut(dto));
        }
        // https://manhole-blimp-glisten.ngrok-free.dev/api/Ordere/OrderConfirmation
        [HttpGet("OrderConfirmation")]
        [Authorize]
        public async Task<IActionResult> OrderConfirmation()
        {
            return Ok("Well, Order Confirmation!");
        }
    }
}
