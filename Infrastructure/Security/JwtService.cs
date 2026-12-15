namespace CommerceShop.Infrastructure.Security
{
    public class JwtService : IJwtService
    {
        private readonly JwtSettings _settings;
        private readonly IUserRepository _userRepo;
        private readonly SymmetricSecurityKey _signingKey;

        public JwtService(IOptions<JwtSettings> options,IUserRepository userRepository)
        {
            _userRepo = userRepository;
            _settings = options.Value;
            _signingKey = new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes(_settings.SecretKey));
        }

        public int AccessTokenLifetimeSeconds => _settings.AccessTokenMinutes * 60;
        public int RefreshTokenLifetimeDays => _settings.RefreshTokenDays;

        // -------------------------------------------------------------------------
        // GenerateAccessToken
        // -------------------------------------------------------------------------

        public async Task<string> GenerateAccessToken(ApplicationUser user)
        {
            ApplicationUser? userRole = await _userRepo.GetByExpretionAsync(u => u.Email == user.Email,default,r => r.Role);

            // Claims embedded inside the JWT payload
            Claim[] claims =
            [
                // Standard claims
                new(JwtRegisteredClaimNames.Sub,   user.Id.ToString()),
                new(JwtRegisteredClaimNames.Email, user.Email),
                new(JwtRegisteredClaimNames.Jti,   Guid.NewGuid().ToString()),
                new(JwtRegisteredClaimNames.Iat,
                DateTimeOffset.UtcNow.ToUnixTimeSeconds().ToString(),
                ClaimValueTypes.Integer64),

                // Custom claims used by [Authorize(Roles = "...")] and the /me endpoint
                new(ClaimTypes.NameIdentifier, user.Id.ToString()),
                new(ClaimTypes.Name,           user.FullName),
                new(ClaimTypes.Email,          user.Email),
                new(ClaimTypes.Role,           userRole.Role.Name),
            ];
            // 
            var tokenDescriptor = new SecurityTokenDescriptor
            {
                Subject = new ClaimsIdentity(claims),
                Expires = DateTime.UtcNow.AddMinutes(_settings.AccessTokenMinutes),
                Issuer = _settings.Issuer,
                Audience = _settings.Audience,
                SigningCredentials = new SigningCredentials(_signingKey, SecurityAlgorithms.HmacSha256Signature)
            };

            var handler = new JwtSecurityTokenHandler();
            SecurityToken token = handler.CreateToken(tokenDescriptor);
            return handler.WriteToken(token);
        }

        // -------------------------------------------------------------------------
        // GenerateRefreshTokenValue
        // -------------------------------------------------------------------------

        public string GenerateRefreshTokenValue()
        {
            // 64 cryptographically random bytes → URL-safe Base64 string
            // Result is a 86-character string with negligible collision probability
            byte[] randomBytes = RandomNumberGenerator.GetBytes(64);
            return Convert.ToBase64String(randomBytes)
                          .Replace('+', '-')
                          .Replace('/', '_')
                          .TrimEnd('=');
        }

        // -------------------------------------------------------------------------
        // HashToken
        // -------------------------------------------------------------------------

        public string HashToken(string tokenValue)
        {
            // SHA-256 is sufficient here; the raw token is already 64 random bytes.
            // We store the hash so a DB breach cannot be used to forge sessions.
            byte[] hashBytes = SHA256.HashData(Encoding.UTF8.GetBytes(tokenValue));
            return Convert.ToHexString(hashBytes).ToLowerInvariant();
        }

        // -------------------------------------------------------------------------
        // ValidateAccessToken
        // -------------------------------------------------------------------------

        public ClaimsPrincipal? ValidateAccessToken(string token)
        {
            var handler = new JwtSecurityTokenHandler();

            var validationParams = new TokenValidationParameters
            {
                ValidateIssuerSigningKey = true,
                IssuerSigningKey = _signingKey,
                ValidateIssuer = true,
                ValidIssuer = _settings.Issuer,
                ValidateAudience = true,
                ValidAudience = _settings.Audience,
                ValidateLifetime = true,
                ClockSkew = TimeSpan.Zero   // no tolerance for expired tokens
            };

            try
            {
                return handler.ValidateToken(token, validationParams, out _);
            }
            catch
            {
                // Invalid signature, expired, malformed — all treated the same way
                return null;
            }
        }

        // Generate OTP
        public string GenerateOtp()
        {
            return RandomNumberGenerator
                .GetInt32(100000, 1000000)
                .ToString();
        }
    }
}
