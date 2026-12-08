namespace CommerceShop.Application.DTOs.Products
{
    public class SubCategoryDto
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "اسم القسم الفرعي مطلوب")]
        [MaxLength(100, ErrorMessage = "لا يمكن أن يتجاوز الاسم 100 حرف")]
        public string Name { get; set; } = string.Empty;

        [MaxLength(500, ErrorMessage = "لا يمكن أن يتجاوز الوصف 500 حرف")]
        public string? Description { get; set; }

        [Required]
        public string slug { get; set; } = string.Empty;
        public bool IsActive { get; set; } = true;

        [Required(ErrorMessage = "معرف القسم الرئيسي مطلوب")]
        public int CategoryId { get; set; }
    }
}
