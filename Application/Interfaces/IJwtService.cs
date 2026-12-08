namespace CommerceShop.Application.Interfaces
{
    // مسؤول عن كل العمليات المتعلقة بالـ JWT Authentication والـ Refresh Tokens في المشروع
    public interface IJwtService
    {
        /// <summary>Generates a signed JWT access token for the given user.</summary>
        Task<string> GenerateAccessToken(ApplicationUser user);

        /// <summary>
        /// Generates a cryptographically random refresh token (raw value).
        /// The caller is responsible for hashing it before storing.
        /// </summary>
        string GenerateRefreshTokenValue();

        /// <summary>
        /// Computes SHA-256 hash of the given token value.
        /// This hash is what gets stored in the database.
        /// </summary>
        string HashToken(string tokenValue);

        /// <summary>
        /// Validates a JWT access token and returns its ClaimsPrincipal.
        /// Returns null if the token is invalid or expired.
        /// </summary>
        ClaimsPrincipal? ValidateAccessToken(string token);

        // Generate OTP
        string GenerateOtp();

        /// <summary>Access token lifetime in seconds (for ExpiresIn response field).</summary>
        int AccessTokenLifetimeSeconds { get; }

        /// <summary>Refresh token lifetime in days.</summary>
        int RefreshTokenLifetimeDays { get; }
    }
}
