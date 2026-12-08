namespace CommerceShop.Infrastructure.Repositories.Product
{
    public class ProductVedioRepository : GenaricRepository<ProductVideo> , IProductVedioRepository
    {
        public ProductVedioRepository(AppDbContext context ) : base(context)
        {
        }
    }
}
