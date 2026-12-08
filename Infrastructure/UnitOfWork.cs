namespace CommerceShop.Infrastructure
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly AppDbContext _context;

        public UnitOfWork(AppDbContext context)
        {
            _context = context;
        }
        public async Task BeginTransactionAsync()
            => await _context.Database.BeginTransactionAsync();

        public async Task CommitTransactionAsync()
            => await _context.Database.CommitTransactionAsync();

        public async Task RollbackAsync()
            => await _context.Database.RollbackTransactionAsync();

        // save any change in database
        public async Task SaveChangesAsync()
            => await _context.SaveChangesAsync();
    }
}
