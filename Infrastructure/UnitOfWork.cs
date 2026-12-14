// حافظ على أي using خاصة بمشروعك (AppDbContext و IUnitOfWork)
namespace CommerceShop.Infrastructure
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly AppDbContext _context;
        public UnitOfWork(AppDbContext context)
        {
            _context = context;
        }
        public async Task BeginTransactionAsync(CancellationToken cancellationToken = default)
            => await _context.Database.BeginTransactionAsync(cancellationToken);
        public async Task CommitTransactionAsync(CancellationToken cancellationToken = default)
            => await _context.Database.CommitTransactionAsync(cancellationToken);
        public async Task RollbackAsync(CancellationToken cancellationToken = default)
        {
            if (_context.Database.CurrentTransaction is not null)
                await _context.Database.RollbackTransactionAsync(cancellationToken);
            // مسح التغييرات المتتبعة عشان ما تتحفظش في SaveChanges تاني
            _context.ChangeTracker.Clear();
        }
        public async Task SaveChangesAsync(CancellationToken cancellationToken = default)
            => await _context.SaveChangesAsync(cancellationToken);
    }
}