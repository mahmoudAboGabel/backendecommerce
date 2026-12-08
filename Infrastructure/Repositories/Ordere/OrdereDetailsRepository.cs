
namespace CommerceShop.Infrastructure.Repositories.Ordere
{
    public class OrdereDetailsRepository : GenaricRepository<OrderItem> , IOrdereDetailsRepository
    {
        private readonly AppDbContext _context;
        public OrdereDetailsRepository(AppDbContext context) : base(context)
        {
            _context = context;
        }
        public async Task<List<SalesByCategoryDto>> SalesByCate()
        {
            return await _context.OrderItems
                .AsNoTracking()
                .Where(o => o.Order.OrderStatusId != 1 &&
                            o.Order.OrderStatusId != 5)
                .GroupBy(x => x.Product.Category.Name)
                .Select(g => new SalesByCategoryDto
                {
                    CategoryName = g.Key,
                    FinalPrice = g.Sum(x => x.FinalPrice)
                })
                .ToListAsync();
        }
    }
}
