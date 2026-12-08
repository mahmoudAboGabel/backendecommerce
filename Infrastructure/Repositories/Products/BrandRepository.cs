namespace CommerceShop.Infrastructure.Repositories.Product
{
    public class BrandRepository : GenaricRepository<Brand> , IBrandRepository
    {
        public BrandRepository(AppDbContext context) : base(context)
        {
        }
    }
}
