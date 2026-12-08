namespace CommerceShop.Infrastructure.Repositories.Product
{
    public class ProductImageRepository : GenaricRepository<ProductImage>,IProductImageRepository
    {
        public ProductImageRepository(AppDbContext context) : base(context)
        {
        }
    }
}
