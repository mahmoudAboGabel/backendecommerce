namespace CommerceShop.Models.Identity
{
    public class Citie
    {
        public int Id { get; set; } // Primary Key

        [Required]
        public string Name { get; set; } = null!;// اسم المدينة

        public decimal ShippingPrice { get; set; } // سعر الشحن

        public string? Notes { get; set; } // ملاحظات (اختياري)

        public ICollection<ApplicationUser> Useres { get; set; } = new List<ApplicationUser>();
    }
}
