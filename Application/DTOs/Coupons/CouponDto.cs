namespace CommerceShop.Application.DTOs.Coupons
{
    public class CouponDto
    {
        public int Id { get; set; }
        public string Code { get; set; }
        public string slug { get; set; }
        public int? MaxUsage { get; set; }
        public int? UserUsed { get; set; }
        public int? Remainig => MaxUsage.HasValue ? Math.Max(0, MaxUsage.Value - (UserUsed ?? 0)) : null;
        public string Description { get; set; }
        public decimal discountValue { get; set; }
        public DateTime ExpiryDate { get; set; }

        public bool IsActive { get; set; } = true; 
        public bool isPercentage { get; set; } = false; 

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public List<UserInfoDto>? userInfoDtos { get; set; }
    }
}
