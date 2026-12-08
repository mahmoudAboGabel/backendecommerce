namespace CommerceShop.Infrastructure.Repositories.Discount
{
    public class DiscountTypeRepo : GenaricRepository<DiscountType> , IDiscountTypeRepo
    {
        public DiscountTypeRepo(AppDbContext appDbContext) : base(appDbContext) { }
    }
}
