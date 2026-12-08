namespace CommerceShop.Infrastructure.Repositories.Product
{
    public class SizeRepository : GenaricRepository<Size> , ISizeRepository
    {
        public SizeRepository(AppDbContext context) : base(context) { }
    }
}
