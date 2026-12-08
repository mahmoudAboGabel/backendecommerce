namespace CommerceShop.Application.DTOs.Auth
{
    /// <summary>
    /// Compact user info embedded inside AuthResponse.
    /// </summary>
    public sealed record UserInfoDto
    {
        public string Id { get; set; }
        public string FullName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Role { get; set; } = string.Empty;
    }
}
