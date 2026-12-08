namespace CommerceShop.Application.DTOs.Products
{
    public class ProductImageDto
    {
        public int Id { get; set; }
        public string ImageUrl { get; set; } = string.Empty;
        public bool Ismain {  get; set; }
    }
}
