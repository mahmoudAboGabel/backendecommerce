namespace CommerceShop.Infrastructure.Repositories.Coupons
{
    public class CouponRepo : GenaricRepository<Coupon>, ICouponRepo
    {
        private readonly AppDbContext _context;
        public CouponRepo(AppDbContext context) : base(context) 
        {
            _context = context;
        }
        public async Task<List<CouponDto>> GetCouponsaAllAsync()
        {
            return await _context.Coupons
                .AsNoTracking()
                .Select(c => new CouponDto
                {
                    Id = c.Id,
                    Code = c.Code,
                    MaxUsage = c.MaxUsage,
                    slug = c.Slug,

                    UserUsed = c.UserCoupons.Count(),

                    Description = c.Description,
                    discountValue = c.DiscountValue,
                    ExpiryDate = c.ExpiryDate,
                    IsActive = c.IsActive,
                    isPercentage = c.isPercentage,
                    CreatedAt = c.CreatedAt,

                    userInfoDtos = c.UserCoupons
                        .Select(uc => new UserInfoDto
                        {
                            Id = uc.User.Id,
                            FullName = uc.User.FullName,
                            Email = uc.User.Email,
                            Role = uc.User.Role.Name
                        })
                        .ToList()
                })
                .ToListAsync();
        }
    }
}
