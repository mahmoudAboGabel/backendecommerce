namespace CommerceShop.Models.Product
{
    public class Category
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [MaxLength(100)]
        public string Name { get; set; } = string.Empty;
        [Required]
        [MaxLength(150)]
        public string Slug { get; set; } = null!;

        [MaxLength(500)]
        public string? Description { get; set; }

        public bool IsActive { get; set; } = true;


        // Navigation Property

        public ICollection<Product> Products { get; set; }
            = new List<Product>();

        public ICollection<SubCategory> subcategory { get; set; }
            = new List<SubCategory>();
    }
}
