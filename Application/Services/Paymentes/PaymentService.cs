namespace CommerceShop.Application.Services.Paymentes
{
    public class PaymentService : IPaymentService
    {
        private readonly IPaymentRepository _paymentRepository;
        private readonly IPaymentMethodRepository _paymentMethodRepository;
        private readonly IOrdereRepository _orderRepository;
        private readonly IorderstatushistoryRepository _orderstatushistoryRepository;
        private readonly IUnitOfWork _unitOfWork;

        public PaymentService(
            IPaymentRepository paymentRepository,
            IPaymentMethodRepository paymentMethodRepository,
            IOrdereRepository orderRepository,
            IorderstatushistoryRepository orderstatushistoryRepository,
            IUnitOfWork unitOfWork)
        {
            _paymentRepository = paymentRepository;
            _paymentMethodRepository = paymentMethodRepository;
            _orderRepository = orderRepository;
            _orderstatushistoryRepository = orderstatushistoryRepository;
            _unitOfWork = unitOfWork;
        }
        public async Task<List<PaymentMethoDto>> GetAllPaymentMethodAsync()
        {
            List<PaymentMethoDto> paymentmethodall = await _paymentMethodRepository.GetAll();
            return paymentmethodall;
        }
        public async Task<Payment> CreatePaymentAsync(int orderId, decimal amount, int paymentMethodId)
        {
            await _unitOfWork.BeginTransactionAsync();

            try
            {
                var order = await _orderRepository.GetByIdAsync(orderId);

                if (order == null)
                    throw new NotFoundException("Order not found");

                var totalPaid = await _paymentRepository.GetTotalPaidForOrderAsync(orderId);

                var remaining = order.TotalAmount - totalPaid;

                if (amount <= 0)
                    throw new Exception("Invalid payment amount");

                if (amount > remaining)
                    throw new Exception("Amount exceeds remaining balance");

                var payment = new Payment
                {
                    OrderId = orderId,
                    Amount = amount,
                    PaymentMethodId = paymentMethodId,
                    Status = false
                };

                await _paymentRepository.AddAsync(payment);
                await _unitOfWork.SaveChangesAsync();
                await _unitOfWork.CommitTransactionAsync();

                return payment;
            }
            catch
            {
                await _unitOfWork.RollbackAsync();
                throw;
            }
        }
        //تم وضع علامة على الدفعة بنجاح
        public async Task MarkPaymentAsSuccessfulAsync(int paymentId)
        {
            await _unitOfWork.BeginTransactionAsync();

            try
            {
                var payment = await _paymentRepository.GetByIdAsync(paymentId);

                if (payment == null)
                    throw new NotFoundException("Payment not found");

                payment.Status = true;
                _paymentRepository.Update(payment);

                var totalPaid = await _paymentRepository
                    .GetTotalPaidForOrderAsync(payment.OrderId);

                var order = await _orderRepository.GetByIdAsync(payment.OrderId);

                if (order != null && totalPaid >= order.TotalAmount)
                {
                    order.OrderStatusId = 2; // Paid
                    _orderRepository.Update(order);
                }

                await _unitOfWork.SaveChangesAsync();
                await _unitOfWork.CommitTransactionAsync();
            }
            catch
            {
                await _unitOfWork.RollbackAsync();
                throw;
            }
        }

        // cancel payment operation
        public async Task MarkPaymentAsFailedAsync(int paymentId)
        {
            var payment = await _paymentRepository.GetByIdAsync(paymentId);

            if (payment == null)
                throw new Exception("Payment not found");

            payment.Status = false;
            _paymentRepository.Update(payment);

            await _unitOfWork.SaveChangesAsync();
        }

        //الحصول على المبلغ المتبقي للدفع على الطلب
        public async Task<decimal> GetRemainingAmountAsync(int orderId)
        {
            var order = await _orderRepository.GetByIdAsync(orderId);

            if (order == null)
                throw new NotFoundException("Order not found");
            //يحسب إجمالي المبلغ المدفوع للطلب من خلال جمع جميع الدفعات الناجحة المرتبطة بالطلب
            var totalPaid = await _paymentRepository.GetTotalPaidForOrderAsync(orderId);

            return order.TotalAmount - totalPaid;
        }

        //التحقق مما إذا كان الطلب مدفوعًا بالكامل أم لا
        public async Task<bool> IsOrderFullyPaidAsync(int orderId)
        {
            //الحصول على المبلغ المتبقي للدفع على الطلب
            var remaining = await GetRemainingAmountAsync(orderId);
            return remaining <= 0;
        }

        // update order syates
        public async Task RefundAsync(int paymentId)
        {
            var payment = await _paymentRepository.GetByIdAsync(paymentId);
            if (payment == null)
                throw new Exception("Payment not found");
            if (!payment.Status)
                throw new Exception("Cannot refund a failed payment");

            await _unitOfWork.ExecuteInTransactionAsync(async () =>
            {
                payment.Status = false;
                _paymentRepository.Update(payment);
                await _unitOfWork.SaveChangesAsync();   // احفظ الأول

                var totalPaid = await _paymentRepository.GetTotalPaidForOrderAsync(payment.OrderId);
                var order = await _orderRepository.GetByIdAsync(payment.OrderId);
                if (order != null && totalPaid < order.TotalAmount)
                {
                    order.OrderStatusId = 1;
                    await _unitOfWork.SaveChangesAsync();
                }
            });

            await _unitOfWork.SaveChangesAsync();
        }
        // تعديل حالة الطلب و الدفع ألى تم بعد ما تتم عملية الدفع لنجاح
        public async Task HandlePaymobResultAsync(int paymentId, bool success, long amountCents,string paymobTransactionId,string paymobOrderId)
        {
            await _unitOfWork.BeginTransactionAsync();
            try
            {
                var payment = await _paymentRepository.GetByIdAsync(paymentId) ?? throw new NotFoundException("Payment not found");

                if (payment.Status) { await _unitOfWork.CommitTransactionAsync(); return; } // اتعالج قبل كده (Paymob بيعيد الإرسال)

                if (!success)
                {
                    await _unitOfWork.CommitTransactionAsync();   // لسه false، (يفضل enum Failed)
                    return;
                }

                // تأكد إن المبلغ المدفوع = المبلغ المطلوب
                if (amountCents != (long)Math.Round(payment.Amount * 100))
                    throw new InvalidOperationException("Amount mismatch");

                payment.Status = true;
                payment.PaymobOrderId = paymobOrderId;
                payment.PaymobTransactionId = paymobTransactionId;
                _paymentRepository.Update(payment);
                await _unitOfWork.SaveChangesAsync();           // احفظ الأول
                
                //يحسب إجمالي المبلغ المدفوع للطلب من خلال جمع جميع الدفعات الناجحة المرتبطة بالطلب
                var totalPaid = await _paymentRepository.GetTotalPaidForOrderAsync(payment.OrderId);

                var order = await _orderRepository.GetByIdAsync(payment.OrderId);

                if (order != null && totalPaid >= order.TotalAmount)
                {
                    order.OrderStatusId = 2; // Paid
                    _orderRepository.Update(order);
                    // update data history
                    OrderStatusHistory history = new OrderStatusHistory();
                    history.OrderStatusId = order.OrderStatusId;
                    history.Notes = "تم تأكيد الطلب وجاري تجهيزه | The order has been Paid and is being prepared.";
                    history.OrderId = order.Id;
                    history.ApplicationUserId = order.ApplicationUserID;
                    await _orderstatushistoryRepository.AddAsync(history);
                    await _unitOfWork.SaveChangesAsync();
                }
                await _unitOfWork.CommitTransactionAsync();
            }
            catch { await _unitOfWork.RollbackAsync(); throw; }
        }
        public Task<PagedResult<PaymentListDto>> GetPaymentAllASync(PaginationQuery page)
            => _paymentRepository.GetPaymentAllASync(page);
    }
}
