namespace CommerceShop.Infrastructure.Security
{
    public class JwtSettings
    {
        public const string SectionName = "JwtSettings";

        /// <summary>Secret key used to sign the JWT. Must be at least 32 characters.</summary>
        public string SecretKey { get; init; } = string.Empty;

        /// <summary>Token issuer (e.g. "DecorativeSteel.API").</summary>
        public string Issuer { get; init; } = string.Empty;

        /// <summary>Token audience (e.g. "DecorativeSteel.Admin").</summary>
        public string Audience { get; init; } = string.Empty;

        /// <summary>Access token lifetime in minutes. Default: 30.</summary>
        public int AccessTokenMinutes { get; init; } = 30;

        /// <summary>Refresh token lifetime in days. Default: 7.</summary>
        public int RefreshTokenDays { get; init; } = 7;
    }
}
