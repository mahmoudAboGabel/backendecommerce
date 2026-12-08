namespace CommerceShop.Models.Ordere
{
    public class OrderStatusHistory
    {
        public int Id { get; set; }


        public DateTime ChangedAt { get; set; } = DateTime.Now;
        public string? Notes { get; set; } // Optional notes about the status change.

        public int OrderId { get; set; }
        [ForeignKey(nameof(OrderId))]
        public Order Order { get; set; } = null!;

        public int OrderStatusId { get; set; }
        [ForeignKey(nameof(OrderStatusId))]
        public OrderStatus OrderStatus { get; set; } = null!;

        [Required]
        public string ApplicationUserId { get; set; } = string.Empty;
        [ForeignKey(nameof(ApplicationUserId))]
        public ApplicationUser ApplicationUser { get; set; } = null!;
    }
}
