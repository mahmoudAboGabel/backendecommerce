namespace CommerceShop.Application.DTOs.Discounts
{
    public class DiscountTypeDto
    {
        public int Id { get; set; }
        [Required]
        public string Name { get; set; } = null!; // Percentage, FixedAmount  ملبغ ثابت

        public bool IsActive { get; set; } = true;
    }
}
