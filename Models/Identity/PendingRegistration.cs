namespace CommerceShop.Models.Identity
{
    public class PendingRegistration
    {
        public Guid Id { get; set; }

        public string FullName { get; set; } = string.Empty;

        public string Email { get; set; } = string.Empty;

        public string PhoneNumber { get; set; } = string.Empty;

        public string PasswordHash { get; set; } = string.Empty;

        public string? ProfileImage { get; set; }

        [NotMapped]
        public IFormFile? formFile { get; set; }

        public string RoleName { get; set; } = string.Empty;
        public string Area { get; set; } = string.Empty;
        public string Address { get; set; } = null!;
        public int CityId { get; set; }

        public bool EmailConfirmed { get; set; }

        // OTP
        public string OtpHash { get; set; } = string.Empty;

        public DateTime OtpExpiresAt { get; set; }

        public int OtpAttempts { get; set; }

        public DateTime CreatedAt { get; set; }
    }
}
