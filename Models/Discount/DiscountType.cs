namespace CommerceShop.Models.Discount
{
    public class DiscountType
    {
        public int Id { get; set; }

        [Required]
        public string Name { get; set; } = null!; // Percentage, FixedAmount  ملبغ ثابت
        public string Code { get; set; } = null!;
        public bool IsActive { get; set; } = true;
        public ICollection<Discounts> Discounts { get; set; } = new List<Discounts>();
    }
}
