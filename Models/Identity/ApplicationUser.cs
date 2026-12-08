namespace CommerceShop.Models.Identity
{
    public class ApplicationUser
    {
        public string Id { get; set; } = null!;

        [Required]
        public string FullName { get; set; } = null!;

        [Required]
        public string Email { get; set; } = null!;

        [Required]
        public string PhoneNumber { get; set; } = null!;

        [Required(ErrorMessage = "*")]
        [Display(Name = "العنوان")]
        [StringLength(200)]
        public string Address { get; set; } = null!;

        public string PasswordHash { get; set; } = string.Empty;

        public int RoleId { get; set; }
        public int CityId { get; set; }

        public string? ProfileImage { get; set; }

        [Required(ErrorMessage = "*")]
        [Display(Name = "المساحة")]
        [StringLength(200)]
        public string Area { get; set; } = null!;

        public bool IsActive { get; set; } = true;

        public bool EmailConfirmed { get; set; } = false;

        public DateTime? LastLoginAt { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public DateTime? UpdatedAt { get; set; }

        // Navigation Property
        [ForeignKey(nameof(RoleId))]
        public Role? Role { get; set; } = null;


        [ForeignKey(nameof(CityId))]
        public Citie? Citie { get; set; } = null;

        public ICollection<UserCoupon> userCoupons { get; set; } = new List<UserCoupon>();
        public ICollection<Order> Orders { get; set; } = new List<Order>();
        public ICollection<OrderStatusHistory> OrderStatusHistory { get; set; } = new List<OrderStatusHistory>();
        public ICollection<ProductReview> ProductReview { get; set; } = new List<ProductReview>();
    }
}
