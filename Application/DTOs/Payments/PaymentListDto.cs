namespace CommerceShop.Application.DTOs.Payments
{
    public class PaymentListDto
    {
        public string? TransactionNumber { get; set; }

        public string OrderNumber { get; set; }

        public string CustomerName { get; set; }

        public string PaymentMethod { get; set; }

        public decimal AmountPaid { get; set; }

        public string PaymentStatus { get; set; }

        public DateTime PaymentDate { get; set; }
    }
}
