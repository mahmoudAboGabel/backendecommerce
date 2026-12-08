namespace CommerceShop.Application.DTOs.Discounts
{
    public class DiscountUpdateDto
    {
        [Required]
        public string Name { get; set; }
        [Required]
        public int DiscountTypeId { get; set; }
        [Required]
        [MaxLength(150)]
        public string Slug { get; set; }
        public string? DiscountType { get; set; }

        public string? DiscountImage { get; set; } = string.Empty;

        public IFormFile? FileImage { get; set; }

        public DateTime StartDate { get; set; } = DateTime.UtcNow;

        public DateTime EndDate { get; set; } = DateTime.UtcNow.AddMonths(1);

        public bool IsActive { get; set; } = true;
    }
}
