namespace CommerceShop.Models.Ordere
{
    public class Order
    {
        [Key]
        public int Id { get; set; }

        public DateTime OrderDate { get; set; } = DateTime.UtcNow;

        public decimal SubTotal { get; set; }      // السعر قبل أي خصم
        public decimal DiscountAmount { get; set; } // إجمالي الخصم المطبق DiscountAmount = 5 + العصم الجاي من الطلب
        public decimal TotalAmount { get; set; }    // السعر النهائي بعد الخصم TotalAmount = finalprice - DiscountAmount
        public decimal ShippingCost { get; set; }
        public string OrderNumber { get; set; }
        // customer write note here
        public string? Notes { get; set; }

        public int OrderStatusId { get; set; }
        [ForeignKey(nameof(OrderStatusId))]
        public OrderStatus OrderStatus { get; set; } = null!;

        [Required]
        public string ApplicationUserID { get; set; } = string.Empty;
        [ForeignKey(nameof(ApplicationUserID))]
        public ApplicationUser User { get; set; } = null!;

        public int? CodeId { get; set; }
        [ForeignKey(nameof(CodeId))]
        public Coupon? coupon { get; set; }

        public int PaymentMethodId { get; set; }
        [ForeignKey(nameof(PaymentMethodId))]
        public PaymentMethod? PaymentMethod { get; set; }

        public ICollection<OrderItem> OrderItems { get; set; } = new List<OrderItem>();
        public ICollection<Payment> Payments { get; set; } = new List<Payment>();
        public ICollection<OrderStatusHistory> OrderStatusHistory { get; set; } = new List<OrderStatusHistory>();

        public Order()
        {
            OrderNumber = $"ORD-{Guid.NewGuid().ToString()}-{OrderDate}";
        }
    }
}
