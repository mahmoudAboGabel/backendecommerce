namespace CommerceShop.Infrastructure.Repositories.Payments
{
    public class PaymentRepository : GenaricRepository<Payment> , IPaymentRepository
    {
        private readonly AppDbContext _context;
        public PaymentRepository(AppDbContext context) : base(context)
        {
            _context = context;
        }
        //يحسب إجمالي المبلغ المدفوع للطلب من خلال جمع جميع الدفعات الناجحة المرتبطة بالطلب
        public async Task<decimal> GetTotalPaidForOrderAsync(int orderId)
        {
            return await _context.Payments
                .Where(p => p.OrderId == orderId && p.Status)
                .SumAsync(p => p.Amount);
        }
        public async Task<List<PaymentListDto>> GetPaymentAllASync()
        {
            return await _context.Payments.
                Select(p => new PaymentListDto
                {
                    TransactionNumber = p.PaymobTransactionId,
                    OrderNumber = $"ORD-{p.Order.Id}",
                    CustomerName = p.Order.User.FullName,
                    PaymentMethod = p.PaymentMethod.Name,
                    AmountPaid = p.Amount,
                    PaymentStatus = p.Status == true ? "Successfuly" : "failed",
                    PaymentDate = p.PaymentDate
                }).ToListAsync();
        }
    }
}
