namespace CommerceShop.Exceptions
{
    public class WrongException : ArgumentException
    {
        public WrongException(string message)
            : base(message)
        { }
    }
}
