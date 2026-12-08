namespace CommerceShop.Models.Product
{
    public class ProductVideo
    {
        [Key]
        public int Id { get; set; }

        public string VideoUrl { get;  set; } = null!;

        public bool IsMain { get; set; } = false; // فيديو أساسي لو حابب

        public int ProductId { get; private set; }
        [ForeignKey(nameof(ProductId))]
        public Product Product { get; private set; } = null!;
    }
}
