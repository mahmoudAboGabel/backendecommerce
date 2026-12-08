namespace CommerceShop.Application.DTOs.Products
{
    public class SizeDto
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "اسم المقاس مطلوب")]
        [MaxLength(50, ErrorMessage = "لا يمكن أن يتجاوز المقاس 50 حرفًا")]
        public string Name { get; set; } = string.Empty;
    }
}
