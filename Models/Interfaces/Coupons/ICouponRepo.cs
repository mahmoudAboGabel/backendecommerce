using CommerceShop.Application.DTOs.Coupons;

namespace CommerceShop.Models.Interfaces.Coupons
{
    public interface ICouponRepo : IGenaricRepository<Coupon>
    {
        Task<PagedResult<CouponDto>> GetCouponsaAllAsync(PaginationQuery page);
    }
}
