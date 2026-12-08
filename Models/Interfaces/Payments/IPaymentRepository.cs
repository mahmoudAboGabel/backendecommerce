namespace CommerceShop.Models.Interfaces.Payments
{
    public interface IPaymentRepository : IGenaricRepository<Payment>
    {
        Task<decimal> GetTotalPaidForOrderAsync(int orderId);
        Task<List<PaymentListDto>> GetPaymentAllASync();
    }
}
