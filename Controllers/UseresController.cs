namespace CommerceShop.Controllers
{
    // https://localhost:7227/api/Admin/
    [Authorize(Roles = "Administrator")]
    [Route("api/[controller]")]
    [ApiController]
    public class UseresController : ControllerBase
    {
        private readonly IUseresService _userService;
        public UseresController(
            IUseresService useresService)
        {
            _userService = useresService;
        }
        // https://localhost:7227/api/Useres/GetUserAll
        [HttpGet("GetUserAll")]
        public async Task<IActionResult> GetUserAll([FromQuery] PaginationQuery page)
            => Ok(await _userService.GetUserAll(page));

        [HttpGet("GetUserDetail")]
        public async Task<IActionResult> GetUserDetailAsync([FromQuery] string UserId)
        {
            return Ok(await _userService.GetUserDetail(UserId));
        }

        [HttpPut("StateUser")]
        public async Task<IActionResult> StateUser(string USerId, bool Active)
        {
            await _userService.StateUser(USerId, Active);
            return Ok();
        }
        [HttpDelete("Delete")]
        public async Task<IActionResult> Delete(string USerId, CancellationToken cancellationToken = default)
        {
            await _userService.Delete(USerId, cancellationToken);
            return Ok("تم حذف بيانات المستخدم");
        }
    }
}
