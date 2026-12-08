namespace CommerceShop.Application.DTOs.Products
{
    public class ColorDto
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "اسم اللون مطلوب")]
        [MaxLength(50, ErrorMessage = "لا يمكن أن يتجاوز اسم اللون 50 حرفًا")]
        public string Name { get; set; } = string.Empty;
    }
}
