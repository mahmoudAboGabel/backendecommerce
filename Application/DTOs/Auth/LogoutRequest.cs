namespace CommerceShop.Application.DTOs.Auth
{
    /// <summary>Request body for POST /api/admin/auth/logout</summary>
    public sealed record LogoutRequest
    {
        [Required]
        public string RefreshToken { get; init; } = string.Empty;
    }
}
