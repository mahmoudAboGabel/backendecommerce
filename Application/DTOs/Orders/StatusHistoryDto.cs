namespace CommerceShop.Application.DTOs.Orders
{
    public class StatusHistoryDto
    {
        public string? UserId  { get; set; }
        public int OrderStutsId { get; set; }
        public int OrderId { get; set; }
        public string Notes { get; set; }
    }
}
