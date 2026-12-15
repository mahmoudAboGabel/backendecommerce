namespace CommerceShop.Application.Interfaces.Paymentes
{
    public interface IPaymentService
    {
        Task<List<PaymentMethoDto>> GetAllPaymentMethodAsync();
        Task<Payment> CreatePaymentAsync(int orderId, decimal amount, int paymentMethodId);

        Task MarkPaymentAsSuccessfulAsync(int paymentId); //تم وضع علامة على الدفعة بنجاح

        Task MarkPaymentAsFailedAsync(int paymentId); //تم وضع علامة على الدفعة كفاشلة

        Task<decimal> GetRemainingAmountAsync(int orderId); //الحصول على المبلغ المتبقي الذي يجب دفعه للطلب

        Task<bool> IsOrderFullyPaidAsync(int orderId); //التحقق مما إذا كان الطلب مدفوعًا بالكامل أم لا
        Task RefundAsync(int paymentId);
        Task HandlePaymobResultAsync(int paymentId, bool success, long amountCents, string paymobTransactionId, string paymobOrderId);

        Task<PagedResult<PaymentListDto>> GetPaymentAllASync(PaginationQuery page);
    }
}
