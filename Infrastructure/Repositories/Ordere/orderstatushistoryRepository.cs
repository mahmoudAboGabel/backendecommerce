namespace CommerceShop.Infrastructure.Repositories.Ordere
{
    public class orderstatushistoryRepository : GenaricRepository<OrderStatusHistory> , IorderstatushistoryRepository
    {
        public orderstatushistoryRepository(AppDbContext context) : base(context) { }
    }
}
