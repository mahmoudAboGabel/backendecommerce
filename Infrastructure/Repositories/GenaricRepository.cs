namespace CommerceShop.Infrastructure.Repositories
{
    public class GenaricRepository<T> : IGenaricRepository<T> where T : class
    {
        protected readonly AppDbContext _context;
        private readonly DbSet<T> _dbSet;

        public GenaricRepository(AppDbContext context)
        {
            _context = context;
            _dbSet = _context.Set<T>();
        }

        public async Task<IEnumerable<T>> GetAllAsync(
            params Expression<Func<T, object>>[] includes)
        {
            return await ApplyIncludes(includes).AsNoTracking().ToListAsync();
        }

        public async Task<T> GetByIdAsync(int id)
        {
            return await _dbSet.FindAsync(id);
        }
        public async Task<T> GetByIdAsync(string id)
        {
            return await _dbSet.FindAsync(id);
        }

        public async Task<T?> GetByExpretionAsync(
            Expression<Func<T, bool>> predicate,
            params Expression<Func<T, object>>[] includes)
        {
            return await ApplyIncludes(includes)
                .FirstOrDefaultAsync(predicate);
        }

        public async Task AddAsync(T entity)
        {
            await _dbSet.AddAsync(entity);
        }
        public async Task AddAsync(IEnumerable<T> entity)
        {
            await _dbSet.AddRangeAsync(entity);
        }
        public async Task<bool> ExistsAsync(Expression<Func<T, bool>> predicate)
        {
            return await _dbSet.AnyAsync(predicate);
        }
        public void Update(T entity)
        {
            _dbSet.Update(entity);
        }

        public void Delete(T entity)
        {
            _dbSet.Remove(entity);
        }
        public void Delete(IEnumerable<T> entities)
        {
            _dbSet.RemoveRange(entities);
        }
        public async Task<IEnumerable<T>> FindAsync(
            Expression<Func<T, bool>> predicate,
            params Expression<Func<T, object>>[] includes)
        {
            return await ApplyIncludes(includes)
                .Where(predicate).AsNoTracking()
                .ToListAsync();
        }
        private IQueryable<T> ApplyIncludes(
            params Expression<Func<T, object>>[] includes)
        {
            IQueryable<T> query = _dbSet;

            foreach (var include in includes)
            {
                query = query.Include(include);
            }

            return query;
        }

        public async Task<T?> Unique(string slug)
        {
            var entity = await GetByExpretionAsync(
                e => EF.Property<string>(e, "Slug") == slug
            );
            return entity;
        }
        // Kpis
        public async Task<decimal> SumAsync(
            Expression<Func<T, decimal>> selector,
            Expression<Func<T, bool>> predicate)
        {
            return await _dbSet
                .Where(predicate)
                .SumAsync(selector);
        }
        public async Task<decimal> SumAsync(
            Expression<Func<T, decimal>> selector)
        {
            return await _dbSet
                .SumAsync(selector);
        }
        public async Task<decimal> MinAsync(
            Expression<Func<T, decimal>> selector,
            Expression<Func<T, bool>> predicate)
        {
            return await _dbSet
                .Where(predicate)
                .MinAsync(selector);
        }
        public async Task<decimal> MaxAsync(
            Expression<Func<T, decimal>> selector,
            Expression<Func<T, bool>> predicate)
        {
            return await _dbSet
                .Where(predicate)
                .MaxAsync(selector);
        }
        public async Task<decimal> AverageAsync(
            Expression<Func<T, decimal>> selector,
            Expression<Func<T, bool>> predicate)
        {
            return await _dbSet
                .Where(predicate)
                .AverageAsync(selector);
        }
        public async Task<int> CountAsync(
            Expression<Func<T, bool>> predicate)
        {
            return await _dbSet
                .CountAsync(predicate);
        }
        public async Task<int> CountAsync()
        {
            return await _dbSet
                .CountAsync();
        }
    }
}
