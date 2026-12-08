namespace CommerceShop.Infrastructure.Repositories.Useres
{
    public class PendingRegistrationRepo : IPendingRegistrationRepo
    {
        private readonly AppDbContext _context;

        public PendingRegistrationRepo(AppDbContext context)
        {
            _context = context;
        }
        public async Task AddAsync(
            PendingRegistration pendingRegistration,
            CancellationToken cancellationToken = default)
        {
            await _context.PendingRegistrations.AddAsync(
                pendingRegistration,
                cancellationToken);
        }

        public async Task<PendingRegistration?> GetByIdAsync(
            Guid id,
            CancellationToken cancellationToken = default)
        {
            return await _context.PendingRegistrations
                .FirstOrDefaultAsync(
                    x => x.Id == id,
                    cancellationToken);
        }

        public async Task<PendingRegistration?> GetByEmailAsync(
            string email,
            CancellationToken cancellationToken = default)
        {
            return await _context.PendingRegistrations
                .FirstOrDefaultAsync(
                    x => x.Email == email,
                    cancellationToken);
        }

        public void Remove(
            PendingRegistration pendingRegistration)
        {
            _context.PendingRegistrations.Remove(
                pendingRegistration);
        }
    }
}
