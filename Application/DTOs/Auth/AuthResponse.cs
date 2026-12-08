namespace CommerceShop.Application.DTOs.Auth
{
    // =============================================================================
    // RESPONSE DTOs
    // =============================================================================

    /// <summary>
    /// Returned by /login and /refresh-token.
    /// Contains both tokens and the authenticated user's basic info.
    /// </summary>
    public sealed record AuthResponse
    {
        public string AccessToken { get; init; } = string.Empty;
        public string RefreshToken { get; init; } = string.Empty;

        /// <summary>Access token lifetime in seconds (e.g. 1800 = 30 minutes).</summary>
        public int ExpiresIn { get; init; }

        public UserInfoDto User { get; init; } = new();
    }
}
