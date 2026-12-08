namespace CommerceShop.Application.Interfaces
{
    public interface IEmailService
    {
        Task SendRegistrationOtpAsync(
            string email,
            string fullName,
            string otp,
            CancellationToken cancellationToken = default);
    }
}
