namespace CommerceShop.Application.DTOs.Useres
{
    public class UserDto
    {
        public string Id { get; set; }
        public string Name { get; set; }
        public string Email { get; set; }
        public string PhoneNumber { get; set; }
        public string Address { get; set; }
        public string Area { get; set; }
        public int CountOrders { get; set; }
        public decimal? Lifetimespend { get; set; }
        public string? ProfileImage { get; set; }
        public string CityName { get; set; }
        public string RoleName { get; set; }
        public bool IsActive { get; set; }
        public DateTime Joined { get; set; }
        public List<OrdersHistoryDto?>? Details { get; set; } = null;
    }
}
