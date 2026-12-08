namespace CommerceShop.Infrastructure.Repositories.Coupons
{
    public class UserCouponsRepository : GenaricRepository<UserCoupon> , IUserCouponsRepository
    {
        public UserCouponsRepository(AppDbContext context) : base(context) { }
    }
}
