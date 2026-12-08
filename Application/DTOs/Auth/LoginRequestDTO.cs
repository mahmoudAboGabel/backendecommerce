namespace CommerceShop.Application.DTOs.Auth
{
    /// <summary>Request body for POST /api/admin/auth/login</summary>
    public sealed record LoginRequestDTO
    {
        [Required]
        [EmailAddress]
        [MaxLength(150)]
        public string Email { get; init; } = string.Empty;

        [Required]
        [MinLength(8)]
        [MaxLength(100)]
        public string Password { get; init; } = string.Empty;
    }
}
