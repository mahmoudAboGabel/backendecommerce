namespace CommerceShop.Application.DTOs.Discounts
{
    public class DiscountDto
    {
        public int Id { get; set; }
        [Required]
        public string Name { get; set; } = null!;

        [Required]
        public int DiscountTypeId { get; set; }
        public string Slug { get; set; }
        public string? DiscountType { get; set; }

        public string? DiscountImage { get; set; }

        [Required]
        public IFormFile FileImage { get; set; } = null!;

        public DateTime StartDate { get; set; } = DateTime.UtcNow;

        public DateTime EndDate { get; set; } = DateTime.UtcNow.AddMonths(1);

        public bool IsActive { get; set; } = true;
    }
}
