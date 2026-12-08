namespace CommerceShop.Application.DTOs.OverView
{
    public class TopRatedProductDto
    {
        public string productname { get; set; }
        public string Description { get; set; }
        public string? MainImage { get; set; }
        public int StockQuantity { get; set; }
        public decimal Price { get; set; }
        public decimal AverageRating { get; set; }
        public int ReviewsCount { get; set; }
    }
}
