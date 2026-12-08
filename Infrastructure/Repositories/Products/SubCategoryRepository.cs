namespace CommerceShop.Infrastructure.Repositories.Product
{
    public class SubCategoryRepository : GenaricRepository<SubCategory> , ISubCategoryRepository
    {
        public SubCategoryRepository(AppDbContext context) : base(context){}
    }
}
