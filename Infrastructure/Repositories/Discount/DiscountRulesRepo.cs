namespace CommerceShop.Infrastructure.Repositories.Discount
{
    public class DiscountRulesRepo : GenaricRepository<DiscountRule>, IDiscountRulesRepo
    {
        public DiscountRulesRepo(AppDbContext context) : base(context) 
        {
        }
    }
}
