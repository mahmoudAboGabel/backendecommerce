namespace CommerceShop.Infrastructure.Repositories.Ordere
{
    public class OrderStatsRepository : GenaricRepository<OrderStatus> , IOrderStatsRepository
    {
        private readonly AppDbContext _DbContext;
        public OrderStatsRepository(AppDbContext dbContext) : base(dbContext)
        {
            _DbContext = dbContext;
        }
        public async Task<List<OrderStatsDto>> GetOrderStutsAsync()
        {
            return await _DbContext.ordersatus
                .Select(s => new OrderStatsDto { 
                    Id = s.Id,
                    Name = s.Name,
                }).ToListAsync();
        }
    }
}
