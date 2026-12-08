namespace CommerceShop.Models.Ordere
{
    public class OrderStatus
    {
        public int Id { get; set; }

        public string Name { get; set; } = null!;   // Pending, Paid, Shipped, Delivered, Cancelled 

        public string Code { get; set; } = null!;   // PND, PAID, SHP, DLVD, CNCL

        public bool IsActive { get; set; } = true;

        public ICollection<Order> Orders { get; set; } = new List<Order>();
        public ICollection<OrderStatusHistory> OrderStatusHistory { get; set; } = new List<OrderStatusHistory>();
    }
}
