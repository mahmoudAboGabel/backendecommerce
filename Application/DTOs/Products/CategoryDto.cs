namespace CommerceShop.Application.DTOs.Products
{
    public class CategoryDto
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "اسم القسم مطلوب")]
        [MaxLength(100, ErrorMessage = "لا يمكن أن يتجاوز الاسم 100 حرف")]
        public string Name { get; set; } = string.Empty;

        [MaxLength(500, ErrorMessage = "لا يمكن أن يتجاوز الوصف 500 حرف")]
        public string? Description { get; set; }
        [Required]
        public string slug { get; set; } = null!;

        public bool IsActive { get; set; } = true;
    }
}
