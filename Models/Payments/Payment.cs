namespace CommerceShop.Models.Payments
{
    public class Payment
    {
        public int Id { get; set; }

        public decimal Amount { get; set; } //المبلغ المدفوع في هذه الدفعة من المبلغ الإجمالي للطلب المسدد
        public bool Status { get; set; }
        public string? PaymobOrderId { get; set; } // رقم الطلب في Paymob، يستخدم لتتبع الدفعة في نظام Paymob
        public string? PaymobTransactionId { get; set; } // رقم المعاملة في Paymob، يستخدم لتتبع تفاصيل المعاملة في نظام Paymob
        public DateTime PaymentDate { get; set; } = DateTime.Now;

        public int PaymentMethodId { get; set; }
        [ForeignKey(nameof(PaymentMethodId))]
        public PaymentMethod PaymentMethod { get; set; } = null!;

        public int OrderId { get; set; }
        [ForeignKey(nameof(OrderId))]
        public Order Order { get; set; } = null!;
    }
}
