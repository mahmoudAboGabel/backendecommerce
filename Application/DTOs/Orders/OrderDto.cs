namespace CommerceShop.Application.DTOs.Orders
{
    public class OrderDto
    {
        public int Id { get; set; }
        public string OrderNumber { get; set; }
        public DateTime OrderDate { get; set; }
        public string CustomerName { get; set; }
        public string? CouponCode { get; set; }
        public string Payment { get; set; }
        public string OrderStatus { get; set; }
        
        public string? Notes { get; set; }
        public decimal SubTotal { get; set; }      // السعر قبل أي خصم
        public decimal DiscountAmount { get; set; } // إجمالي الخصم المطبق DiscountAmount = 5 + العصم الجاي من الطلب
        public decimal TotalAmount { get; set; }    // السعر النهائي بعد الخصم TotalAmount = finalprice - DiscountAmount
        public decimal ShippingCost { get; set; }

    }
}
