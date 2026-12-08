namespace CommerceShop.Infrastructure.Repositories.Discount
{
    public class DiscountRepo : GenaricRepository<Discounts>, IDiscountRepo
    {
        public DiscountRepo(AppDbContext context) : base(context) 
        {
        }
    }
}
