namespace CommerceShop.Infrastructure.Repositories.Product
{
    public class CategoryRepository :GenaricRepository<Category> , ICategoryRepository
    {
        public CategoryRepository(AppDbContext context) : base(context){}
    }
}
