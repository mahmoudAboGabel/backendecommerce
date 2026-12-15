namespace CommerceShop.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PaymentController : ControllerBase
    {
        private readonly IPaymentService _IPaymentService;
        private readonly IPaymobService _IPaymobService;

        public PaymentController(
            IPaymentService paymentService,
            IPaymobService paymobService,
            IConfiguration config)
        {
            _IPaymentService = paymentService;
            _IPaymobService = paymobService;
        }
        // https://localhost:7227/api/Payment/methods
        [HttpGet("GetAllmethods")]
        public async Task<IActionResult> GetAllPayment()
        {
            return Ok(await _IPaymentService.GetAllPaymentMethodAsync());
        }

        // https://manhole-blimp-glisten.ngrok-free.dev/Payment/CreatePayment?orderId=30&paymentMethodId=1
        [HttpPost]
        [Authorize]
        public async Task<IActionResult> CreatePayment(int orderId, int paymentMethodId)
        {
            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (userId == null) return Unauthorized();
            //إرسال المستخدم إلى Paymob
            var url = await _IPaymobService.Pay(orderId, paymentMethodId, userId);
            // https://accept.paymob.com/api/acceptance/iframes/1010982?payment_token={key = await CreatePaymentKeyAsync(token, paymobOrderId, order, integrationId);}
            return Ok(new { url });
        }
        // https://manhole-blimp-glisten.ngrok-free.dev/api/Payment/webhook
        [HttpPost("webhook")]
        [AllowAnonymous]
        public async Task<IActionResult> PaymobWebhook([FromQuery] string? hmac, [FromBody] JsonElement body)
        {
            if (!body.TryGetProperty("obj", out var obj)) return BadRequest();
            if (!_IPaymobService.IsValidHmac(obj, hmac)) return Unauthorized();

            var paymobTransactionId = obj.GetProperty("id").GetInt64();

            var orderElement = obj.GetProperty("order");

            var paymobOrderId = orderElement.GetProperty("id").GetInt64();

            var merchantId = orderElement
                .GetProperty("merchant_order_id")
                .GetString();

            if (!int.TryParse(merchantId?.Split('-')[0], out var paymentId))
                return Ok();

            if (obj.GetProperty("pending").GetBoolean()) return Ok();


            // تعديل حالة الطلب و الدفع ألى تم بعد ما تتم عملية الدفع لنجاح
            await _IPaymentService.HandlePaymobResultAsync(
                paymentId,
                obj.GetProperty("success").GetBoolean(),
                obj.GetProperty("amount_cents").GetInt64(),
                paymobTransactionId.ToString(),
                paymobOrderId.ToString());

            return Ok();   // لازم 200 وإلا Paymob هيعيد الإرسال
        }

        [HttpGet("GetPaymentAll")]
        [Authorize(Roles = "Administrator")]
        public async Task<IActionResult> GetPaymentAllASync([FromQuery] PaginationQuery page)
            => Ok(await _IPaymentService.GetPaymentAllASync(page));
    }
}
