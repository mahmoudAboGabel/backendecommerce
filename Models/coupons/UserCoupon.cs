namespace CommerceShop.Models.coupons
{
    public class UserCoupon
    {
        public int Id { get; set; }

        public string UserId { get; set; } = null!;
        public ApplicationUser User { get; set; } = null!;

        public int CouponId { get; set; }
        public Coupon Coupon { get; set; } = null!;

        public bool IsUsed { get; set; } = false;

        public DateTime? UsedDate { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}
