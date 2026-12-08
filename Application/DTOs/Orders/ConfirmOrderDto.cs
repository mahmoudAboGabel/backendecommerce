namespace CommerceShop.Application.DTOs.Orders
{
    public class ConfirmOrderDto
    {
        [Required]
        public int Id { get; set; }
        [Required]
        public string OrderNumber { get; set; }
        [Required]
        public decimal Amount { get; set; }
        [Required]
        public string PaymentMethod { get; set; }
        [Required]
        public string OrderStatus { get; set; }
    }
}
