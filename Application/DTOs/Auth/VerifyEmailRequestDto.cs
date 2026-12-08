namespace CommerceShop.Application.DTOs.Auth
{
    public class VerifyEmailRequestDto
    {
        public Guid RegistrationId { get; set; }

        public string Otp { get; set; } = null!;
    }
}
