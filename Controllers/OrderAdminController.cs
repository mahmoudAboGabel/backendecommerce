namespace CommerceShop.Controllers
{
    [Authorize(Roles = "Administrator")]
    [Route("api/[controller]")]
    [ApiController]
    public class OrderAdminController : ControllerBase
    {
        private readonly IOrderDachboardService _orderDachboardService;
        public OrderAdminController(
            IOrderDachboardService orderDachboardService)
        {
            _orderDachboardService = orderDachboardService;
        }
        [HttpGet]
        public async Task<IActionResult> OrderOverview([FromQuery] PaginationQuery page)
            => Ok(await _orderDachboardService.GetOrderOverview(page));
        [HttpGet("OrderStuts")]
        public async Task<IActionResult> GetOrderStutsAsync()
        {
            return Ok(await _orderDachboardService.GetOrderStutsAsync());
        }
        [HttpPut("UpdateStatus")]
        public async Task<IActionResult> UpdateStatus(int Id, int orderstatusId)
        {
            await _orderDachboardService.UpdateStatusAsync(Id, orderstatusId);
            return Ok("Order Stuts Updated!");
        }
        [HttpGet("GetOrderDetails")]
        public async Task<IActionResult> GetOrderDetails(string orderNumber)
        {
            var order = await _orderDachboardService.GetOrderDetailsAsync(orderNumber);

            return Ok(order);
        }
        [HttpPost("AddStatusHistory")]
        public async Task<IActionResult> AddStatusHistory(StatusHistoryDto dto)
        {
            dto.UserId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

            await _orderDachboardService.AddStatusHistory(dto);

            return Ok("Order Stuts Addedd Successfuly!");
        }
    }
}
