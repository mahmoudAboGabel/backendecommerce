namespace CommerceShop.Models.Payments
{
    public class PaymentMethod
    {
        public int Id { get; set; } // One each Transaction

        public string Name { get; set; } = null!; // Credit Card, Visa Card, Fawry
        public string Code { get; set; } = null!; // CC, VC, FWRY

        public bool IsActive { get; set; } = true;

        public ICollection<Payment> Payments { get; set; } = new List<Payment>();
    }
}
