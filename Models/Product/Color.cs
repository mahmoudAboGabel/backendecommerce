namespace CommerceShop.Models.Product
{
    public class Color
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [MaxLength(50)]
        public string Name { get; set; } = string.Empty;


        // Navigation Property

        public ICollection<Product> Products { get; set; }
            = new List<Product>();
    }
}
