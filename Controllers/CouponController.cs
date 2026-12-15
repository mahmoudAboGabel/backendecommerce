namespace CommerceShop.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(Roles = "Administrator")]
    public class CouponController : ControllerBase
    {
        private readonly ICouponService _couponService;
        public CouponController(ICouponService couponService)
        {
            _couponService = couponService;
        }
        [HttpGet]
        public async Task<IActionResult> GetCouponsaAllAsync([FromQuery] PaginationQuery page)
            => Ok(await _couponService.GetCouponsaAllAsync(page));

        [HttpPost]
        public async Task<IActionResult> AddCouponAsync(CouponDto dto)
        {
            await _couponService.AddCoupon(dto);
            return Ok("Add Suc!");
        }

        [HttpPut]
        public async Task<IActionResult> UpdateCouponAsync(int Id, CouponDto dto)
        {
            await _couponService.UpdateCoupon(Id, dto);
            return Ok("Updated Suc!");
        }

        [HttpDelete]
        public async Task<IActionResult> DeleteCouponAsync(int Id, CancellationToken cancellationToken = default)
        {
            await _couponService.DeleteCoupon(Id, cancellationToken);
            return Ok("delete Suc!");
        }
    }
}
