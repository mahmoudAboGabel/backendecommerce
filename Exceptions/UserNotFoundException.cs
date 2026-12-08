namespace CommerceShop.Exceptions
{
    public class UserNotFoundException : UnauthorizedAccessException
    {
        public UserNotFoundException(string message)
            : base(message)
        { }
    }
}
