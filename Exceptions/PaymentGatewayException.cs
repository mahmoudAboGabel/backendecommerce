namespace CommerceShop.Exceptions
{
    public class PaymentGatewayException : ArgumentException
    {
        public PaymentGatewayException(string message)
            : base(message)
        { }
    }
}
