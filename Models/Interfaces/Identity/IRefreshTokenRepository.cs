namespace CommerceShop.Models.Interfaces.Identity
{
    public interface IRefreshTokenRepository : IGenaricRepository<RefreshToken>
    {
        /// <summary>
        /// Finds an active (non-expired, non-revoked) refresh token by its hash.
        /// Includes the User + Role navigation properties.
        /// Returns null if not found or no longer active.
        /// </summary>
        Task<RefreshToken?> GetActiveTokenAsync(string tokenHash);

        /// <summary>
        /// Revokes a single token by setting RevokedAt = UtcNow.
        /// Issues a direct UPDATE — no entity load required.
        /// </summary>
        Task RevokeTokenAsync(string tokenHash);
    }
}
