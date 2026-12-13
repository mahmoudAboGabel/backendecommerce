namespace CommerceShop.Models.coupons
{
    public class Coupon
    {
        public int Id { get; set; }

        [Required]
        public string Code { get; set; } = null!;

        // Global usage
        public int? MaxUsage { get; set; }   // nullable لو غير محدود
        [Required]
        [MaxLength(150)]
        public string Slug { get; set; } = null!;

        [Required]
        public string Description { get; set; } = null!;

        public decimal DiscountValue { get; set; }

        public DateTime ExpiryDate { get; set; }

        public bool IsActive { get; set; } = true;
        public bool isPercentage { get; set; } = false;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public ICollection<UserCoupon> UserCoupons { get; set; } = new List<UserCoupon>();
        public ICollection<Order> Orders { get; set; } = new List<Order>();
    }
}
