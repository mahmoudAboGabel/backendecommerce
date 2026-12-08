using CommerceShop.Application.DTOs.Coupons;

namespace CommerceShop.Models.Interfaces.Coupons
{
    public interface ICouponRepo : IGenaricRepository<Coupon>
    {
        Task<List<CouponDto>> GetCouponsaAllAsync();
    }
}
