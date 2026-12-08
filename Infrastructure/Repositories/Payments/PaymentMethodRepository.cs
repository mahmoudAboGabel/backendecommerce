namespace CommerceShop.Infrastructure.Repositories.Payments
{
    public class PaymentMethodRepository : GenaricRepository<PaymentMethod> ,IPaymentMethodRepository
    {
        private readonly AppDbContext _context;
        public PaymentMethodRepository(AppDbContext context) :base(context)
        {
            _context = context;
        }
        public async Task<List<PaymentMethoDto>> GetAll()
        {
            return await _context.PaymentMethods
                .Select(m => new PaymentMethoDto
                {
                    Name = m.Name,
                    Code = m.Code,
                }).ToListAsync();
        }
    }
}
