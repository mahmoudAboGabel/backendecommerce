namespace CommerceShop.Controllers
{
    [Route("api/admin/[controller]")]
    [ApiController]
    [Authorize(Roles = "Administrator")]
    public class OverviewController : ControllerBase
    {
        private readonly IOverViewService _viewService;
        public OverviewController(IOverViewService overViewService)
        {
            _viewService = overViewService;
        }
        // api/admin/OverView/sales-by-category
        [HttpGet("sales-by-category")]
        [OutputCache(PolicyName = "ProductsExportPolicy")]
        public async Task<IActionResult> GetSalesByCategory()
        {
            var result = await _viewService.SalesByCate();

            return Ok(result);
        }
        // api/admin/OverView/Kpis
        [HttpGet("Kpis")]
        [OutputCache(PolicyName = "ProductsExportPolicy")]
        public async Task<IActionResult> Kpis()
        {
            var result = await _viewService.KPIs();

            return Ok(result);
        }
        // api/admin/OverView/Recentorders
        [HttpGet("Recentorders")]
        [OutputCache(PolicyName = "ProductsExportPolicy")]
        public async Task<IActionResult> Recentorders([FromQuery] PaginationQuery page)
            => Ok(await _viewService.Recentorders(page));

        // https://localhost:7227/api/admin/OverView/Bestsellers
        [HttpGet("Bestsellers")]
        [OutputCache(PolicyName = "ProductsExportPolicy")]
        public async Task<IActionResult> GetTopRatedProductsAsync(decimal minAverageRating = 4, int top = 10)
        {
            var result = await _viewService.GetTopRatedProductsAsync(minAverageRating, top);

            return Ok(result);
        }
        [HttpGet("GetLowProduct")]
        [OutputCache(PolicyName = "ProductsExportPolicy")]
        public async Task<IActionResult> GetLowProduct()
        {
            var result = await _viewService.GetLowProduct();

            return Ok(result);
        }
        [HttpGet("revenue/overview")]
        [OutputCache(PolicyName = "ProductsExportPolicy")]
        public async Task<IActionResult> GetRevenueOverview(
            [FromQuery] int days = 7, CancellationToken ct = default)
        {
            if (days is < 1 or > 365)
                return BadRequest("days must be between 1 and 365");

            return Ok(await _viewService.GetRevenueOverviewAsync(days, ct));
        }
    }
}
