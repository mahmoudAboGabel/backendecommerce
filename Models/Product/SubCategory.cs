namespace CommerceShop.Models.Product
{
    public class SubCategory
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

        public int CategoryId { get; set; }
        // Navigation Property

        [ForeignKey("CategoryId")]
        public Category category { get; set; } = null!;
        public ICollection<Product> Products { get; set; }
            = new List<Product>();
    }
}
