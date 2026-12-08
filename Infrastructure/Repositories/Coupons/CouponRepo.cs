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
            List<CouponDto> couponDtos =  await _context.Coupons
                .Select(c => new CouponDto
                {
                    Id = c.Id,
                    Code = c.Code,
                    MaxUsage = c.MaxUsage,
                    slug = c.Slug,
                    UserUsed = _context.UserCoupons.Where(c2 => c2.CouponId == c.Id).Count(),
                    Description = c.Description,
                    Discount = c.DiscountValue,
                    ExpiryDate = c.ExpiryDate,
                    IsActive = c.IsActive,
                    CreatedAt = c.CreatedAt
                }
                ).ToListAsync();
            foreach ( var item in couponDtos )
            {
                item.userInfoDtos = await _context.UserCoupons.Where(u => u.CouponId == item.Id).Select(c => new UserInfoDto
                {
                    FullName = c.User.FullName,
                    Email = c.User.Email,
                    Role = c.User.Role.Name
                }).ToListAsync();
            }
            return couponDtos;
        }
    }
}
