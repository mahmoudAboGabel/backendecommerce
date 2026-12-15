namespace CommerceShop.Application.Interfaces.Coupons
{
    public interface ICouponService
    {
        Task<PagedResult<CouponDto>> GetCouponsaAllAsync(PaginationQuery page);
        Task AddCoupon(CouponDto dto);
        Task UpdateCoupon(int Id, CouponDto dto);
        Task DeleteCoupon(int Id, CancellationToken cancellationToken = default);
    }
}
