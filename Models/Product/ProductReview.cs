namespace CommerceShop.Models.Product
{
    public class ProductReview
    {
        public int Id { get; set; }

        [Range(minimum: 1, maximum: 5)]
        public int Rating { get; set; } // 1 to 5
        [Unicode]
        public string Comment { get; set; } = null!;

        public int ProductId { get; set; }
        public Product Product { get; set; } = null!;

        [Required]
        public string ApplicationUserID { get; set; } = null!;
        [ForeignKey(nameof(ApplicationUserID))]
        public ApplicationUser ApplicationUser { get; set; } = null!;

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}
