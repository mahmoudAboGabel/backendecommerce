namespace CommerceShop.Models.Interfaces.Payments
{
    public interface IPaymentRepository : IGenaricRepository<Payment>
    {
        Task<decimal> GetTotalPaidForOrderAsync(int orderId);
        Task<PagedResult<PaymentListDto>> GetPaymentAllASync(PaginationQuery page);
    }
}
