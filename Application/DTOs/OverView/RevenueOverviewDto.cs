namespace CommerceShop.Application.DTOs.OverView
{
    public class RevenueOverviewDto
    {
        public string Currency { get; set; }
        public decimal GrossSales { get; set; }
        public decimal? GrowthPercentage { get; set; }
        public List<DailyRevenueDto> Points { get; set; }
    }
}
