namespace CommerceShop.Application.DTOs.Auth
{
    public class RegisterResponseDto
    {
        public string Id { get; init; } = null!;
        public string FullName { get; init; } = string.Empty;
        public string Email { get; init; } = string.Empty;
        public string PhoneNumber { get; init; } = string.Empty;
        public string? ProfileImage { get; init; }
        public AuthResponse? InformationToken { get; init; }
        public string Role { get; init; } = string.Empty;
        public string Citie { get; init; } = string.Empty;
        public bool? EmailConfirmed { get; init; }
        public bool IsActive { get; init; }
        public DateTime CreatedAt { get; init; }
    }
}
