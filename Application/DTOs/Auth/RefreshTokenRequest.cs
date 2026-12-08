namespace CommerceShop.Application.DTOs.Auth
{
    /// <summary>Request body for POST /api/admin/auth/refresh-token</summary>
    public sealed record RefreshTokenRequest
    {
        [Required]
        public string RefreshToken { get; init; } = string.Empty;
    }
}
