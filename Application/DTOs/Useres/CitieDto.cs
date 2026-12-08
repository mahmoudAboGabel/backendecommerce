namespace CommerceShop.Application.DTOs.Useres
{
    public class CitieDto
    {
        public int Id { get; set; }
        public string Name { get; set; } = null!;// اسم المدينة

        public decimal ShippingPrice { get; set; } // سعر الشحن
        public string? Notes { get; set; }
    }
}
