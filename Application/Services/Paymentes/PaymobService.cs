namespace CommerceShop.Application.Services.Paymentes
{
    public class PaymobService : IPaymobService
    {
        private readonly HttpClient _httpClient;
        private readonly IConfiguration _config;
        private readonly IUserRepository _userRepository;
        private readonly IOrdereRepository _OrderReposatory;
        private readonly IPaymentMethodRepository _paymentMethodRepository;
        private readonly IPaymentService _PaymentService;
        // ===== HMAC =====
        // الحقول التي تشترط Paymob استخدامها وبنفس الترتيب عند تكوين قيمة HMAC للتحقق من صحة إشعار الدفع (Webhook).
        private static readonly string[] HmacFields = {   
            "amount_cents","created_at","currency","error_occured","has_parent_transaction",
            "id","integration_id","is_3d_secure","is_auth","is_capture","is_refunded",
            "is_standalone_payment","is_voided","order.id","owner","pending",
            "source_data.pan","source_data.sub_type","source_data.type","success"
        };
        // التحقق من صحة توقيع HMAC المرسل من Paymob بمقارنته بالتوقيع المحسوب باستخدام HMAC Secret، للتأكد من أن بيانات الدفع لم يتم التلاعب بها.
        public bool IsValidHmac(JsonElement obj, string? receivedHmac)
        {
            if (string.IsNullOrEmpty(receivedHmac)) return false;
            var concat = string.Concat(HmacFields.Select(f => Read(obj, f)));
            using var h = new HMACSHA512(Encoding.UTF8.GetBytes(_config["Paymob:HmacSecret"]!));
            var computed = Convert.ToHexString(h.ComputeHash(Encoding.UTF8.GetBytes(concat))).ToLowerInvariant();
            return CryptographicOperations.FixedTimeEquals(
                Encoding.UTF8.GetBytes(computed), Encoding.UTF8.GetBytes(receivedHmac.ToLowerInvariant()));
        }
        // استخراج قيمة الحقل المطلوب من JSON، مع دعم الحقول المتداخلة مثل order.id، وتحويل القيم إلى نصوص بالتنسيق المناسب لحساب HMAC.
        private static string Read(JsonElement root, string path)
        {
            var cur = root;
            foreach (var p in path.Split('.'))
            {
                if (cur.ValueKind != JsonValueKind.Object || !cur.TryGetProperty(p, out var next)) return "";
                cur = next;
            }
            return cur.ValueKind switch
            {
                JsonValueKind.True => "true",
                JsonValueKind.False => "false",
                JsonValueKind.Null => "",
                _ => cur.ToString()
            };
        }

        public PaymobService(HttpClient httpClient,
            IConfiguration config,
            IUserRepository userRepository,
            IPaymentMethodRepository paymentMethodRepository,
            IOrdereRepository orderReposatory, 
            IPaymentService paymentService)
        {
            _httpClient = httpClient;
            _config = config;
            _userRepository = userRepository;
            _paymentMethodRepository = paymentMethodRepository;
            _OrderReposatory = orderReposatory;
            _PaymentService = paymentService;
        }

        //إرسال المستخدم إلى Paymob
        public async Task<string> Pay(int orderId, int paymentMethodId, string userId)
        {
            var order = await _OrderReposatory.GetByExpretionAsync(x => x.Id == orderId , default , x => x.PaymentMethod)
                ?? throw new NotFoundException("Order not found");
            if (order.ApplicationUserID != userId) throw new UnauthorizedAccessException();
            // التأكد من ام الطلب ليس معلق
            if (order.OrderStatusId != 1) throw new InvalidOperationException("Order is not payable");
            // craete payment enter database
            var payment = await _PaymentService.CreatePaymentAsync(orderId, order.TotalAmount, paymentMethodId);
            // دفع كاش
            var method = await _paymentMethodRepository.GetByIdAsync(paymentMethodId);
            if (method.Name == "COD")      // بدل الرقم 5
                return $"{_config["Frontend:BaseUrl"]}/order/confirmation?orderId={order.OrderNumber}";

            try
            {
                // Get Authentication token from paymob by my apikey
                var token = await GetAuthTokenAsync();
                // create order in paymob using token
                var paymobOrderId = await CreateOrderAsync(token, order, payment);
                // determin integration 
                var integrationId = await DetermineIntegrationId(paymentMethodId);
                // المفتاح يستخدم لإجراء عملية الدفع من خلال واجهة Paymob API. 
                var key = await CreatePaymentKeyAsync(token, paymobOrderId, order, integrationId);
                // go paymob
                return $"https://accept.paymob.com/api/acceptance/iframes/{_config["Paymob:IframeId"]}?payment_token={key}";
            }
            catch
            {
                // cancel payment operation
                await _PaymentService.MarkPaymentAsFailedAsync(payment.Id);
                throw;
            }
        }
        // هذا الأسلوب يقوم بالحصول على رمز المصادقة (auth token) من Paymob باستخدام مفتاح API الخاص بك. يتم إرسال طلب POST إلى نقطة النهاية الخاصة بالمصادقة في Paymob، ويتم تضمين مفتاح API في جسم الطلب. بعد استلام الاستجابة، يتم استخراج رمز المصادقة من البيانات المستلمة وإرجاعه لاستخدامه في الطلبات التالية.
        public async Task<string> GetAuthTokenAsync()
        {
            var response = await _httpClient.PostAsJsonAsync(
                "https://accept.paymob.com/api/auth/tokens",
                new
                {
                    api_key = _config["Paymob:ApiKey"]
                });
            response.EnsureSuccessStatusCode();
            var result = await response.Content.ReadFromJsonAsync<PaymobOrderResponse>();
            return result.token; // token هو رمز المصادقة الذي ستستخدمه في الطلبات التالية للتفاعل مع واجهة Paymob API. هذا الرمز يضمن أن الطلبات القادمة من تطبيقك مصرح بها ويمكنها الوصول إلى الموارد المطلوبة في Paymob.
        }
        // هذا الأسلوب يقوم بإنشاء طلب جديد في Paymob باستخدام رمز المصادقة الذي تم الحصول عليه من GetAuthTokenAsync. يتم إرسال تفاصيل الطلب مثل المبلغ والعملة وغيرها إلى Paymob، ويتم استلام معرف الطلب (orderId) الذي سيتم استخدامه لاحقًا لإنشاء مفتاح الدفع.
        public async Task<int> CreateOrderAsync(string token, Order order, Payment payment)
        {
            var response = await _httpClient.PostAsJsonAsync(
                "https://accept.paymob.com/api/ecommerce/orders",
                new
                {
                    auth_token = token,
                    delivery_needed = true,
                    amount_cents = (long)Math.Round(order.TotalAmount * 100, MidpointRounding.AwayFromZero),
                    merchant_order_id = $"{payment.Id}-{DateTimeOffset.UtcNow.ToUnixTimeSeconds()}",
                    currency = "EGP"
                });
            var responseBody = await response.Content.ReadAsStringAsync();

            if (!response.IsSuccessStatusCode)
            {
                throw new PaymentGatewayException(
                    $"Status: {response.StatusCode}\nResponse: {responseBody}");
            }
            //response.EnsureSuccessStatusCode();
            var result = await response.Content.ReadFromJsonAsync<PaymobOrderResponse>();
            return result.id;
        }

        // هذا الأسلوب يقوم بإنشاء مفتاح دفع (payment key) في Paymob باستخدام رمز المصادقة ومعرف الطلب الذي تم إنشاؤه في CreateOrderAsync. يتم إرسال تفاصيل الدفع مثل المبلغ والعملة وغيرها إلى Paymob، ويتم استلام مفتاح الدفع الذي سيتم استخدامه لإجراء عملية الدفع.
        public async Task<string> CreatePaymentKeyAsync(string token, int orderId, Order order, int integrationId)
        {
            ApplicationUser? user = await _userRepository.
                GetByExpretionAsync(u => u.Id == order.ApplicationUserID,default,x => x.Citie);

            if (user == null)
                throw new NotFoundException("User not found");

            var response = await _httpClient.PostAsJsonAsync(
                "https://accept.paymob.com/api/acceptance/payment_keys",
                new
                {
                    auth_token = token,
                    amount_cents = (long)Math.Round(order.TotalAmount * 100, MidpointRounding.AwayFromZero),
                    expiration = 3600,
                    order_id = orderId,
                    // Prepare billing data based on the user's information. If any field is missing, use "NA" as a placeholder.
                    billing_data = new
                    {
                        apartment = "NA",
                        email = user.Email,
                        floor = "NA",
                        first_name = user.FullName,
                        last_name = "NA",
                        street = user.Area,
                        building = "NA",
                        phone_number = user.PhoneNumber,
                        shipping_method = order.PaymentMethod.Name ?? "NA",
                        postal_code = "NA",
                        city = user.Citie.Name ?? "NA",
                        country = user.Address,
                        state = "NA"
                    },
                    currency = "EGP",
                    integration_id = integrationId
                });
            var responseBody = await response.Content.ReadAsStringAsync();

            if (!response.IsSuccessStatusCode)
            {
                throw new Exception(
                    $"Status: {response.StatusCode}\nResponse: {responseBody}");
            }
            //response.EnsureSuccessStatusCode();
            //Get wallet or card integration id based on the payment method

            var result = await response.Content.ReadFromJsonAsync<PaymobPaymentKeyResponse>();

            return result.token;// token هو مفتاح الدفع الذي تم إنشاؤه في Paymob. هذا المفتاح يستخدم لإجراء عملية الدفع من خلال واجهة Paymob API. عند استلام هذا المفتاح، يمكنك استخدامه لإرسال طلبات الدفع إلى Paymob لتنفيذ المعاملات المالية بناءً على تفاصيل الطلب والمستخدم.
        }

        // Get Integration ID   
        public async Task<int> DetermineIntegrationId(int paymentMethodId)
        {
            var paymentMethodObj =
                await _paymentMethodRepository.GetByIdAsync(paymentMethodId);

            if (paymentMethodObj == null)
                throw new ArgumentException("Payment method not found");

            string paymentMethod = paymentMethodObj.Code?.Trim().ToUpperInvariant();

            return paymentMethod switch
            {
                "CC" => int.Parse(_config["Paymob:CardIntegrationId"]!),

                "VC" => int.Parse(_config["Paymob:WalletIntegrationId"]!),

                "FWRY" => int.Parse(_config["Paymob:KioskIntegrationId"]!),

                "COD" => throw new InvalidOperationException(
                    "Cash on Delivery does not require Paymob integration"),

                "PP" => throw new NotSupportedException(
                    "PayPal integration is not implemented yet"),

                _ => throw new ArgumentException(
                    $"Invalid payment method code: {paymentMethod}")
            };
        }
    }
}
