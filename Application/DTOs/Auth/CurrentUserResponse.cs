namespace CommerceShop.Application.DTOs.Auth
{
    /// <summary>
    /// Returned by GET /api/admin/auth/me.
    /// Includes role and permissions.
    /// </summary>
    public sealed record CurrentUserResponse
    {
        public string Id { get; init; }
        public string FullName { get; init; } = string.Empty;
        public string Email { get; init; } = string.Empty;
        public string? ProfileImage { get; init; }
        public string Role { get; init; } = string.Empty;
        public DateTime? LastLoginAt { get; init; }
    }
}
