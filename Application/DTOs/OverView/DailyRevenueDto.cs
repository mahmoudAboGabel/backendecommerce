namespace CommerceShop.Application.DTOs.OverView
{
    public class DailyRevenueDto
    {
        public DateOnly Date { get;set; }
        public string Day { get; set; }
        public decimal Amount { get; set; }
    }
}
