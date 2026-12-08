namespace CommerceShop.Infrastructure.Repositories.Useres
{
    public class RefreshTokenRepository : GenaricRepository<RefreshToken>,IRefreshTokenRepository
    {
        private readonly AppDbContext _context;

        public RefreshTokenRepository(AppDbContext context) : base(context)    
        {
            _context = context;
        }

        public async Task RevokeTokenAsync(string tokenHash)
        {
            await _context.RefreshTokens
                .Where(rt => rt.Token == tokenHash && rt.RevokedAt == null)
                .ExecuteUpdateAsync(
                    s => s.SetProperty(rt => rt.RevokedAt, DateTime.UtcNow));
        }
        /// <inheritdoc/>
        public async Task<RefreshToken?> GetActiveTokenAsync(string tokenHash)
        {
            if (string.IsNullOrWhiteSpace(tokenHash))
                return null;

            return await _context.RefreshTokens
                .AsNoTracking()
                .Include(rt => rt.User)
                    .ThenInclude(u => u.Role)
                .FirstOrDefaultAsync(
                    rt => rt.Token == tokenHash &&
                          rt.RevokedAt == null &&   // not revoked
                          rt.ExpiresAt > DateTime.UtcNow);// not expired;
        }
    }
}
