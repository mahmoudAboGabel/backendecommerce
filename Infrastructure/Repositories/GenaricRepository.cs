// حافظ على أي using خاصة بمشروعك (AppDbContext و PagedResult)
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
        public async Task<List<T>> GetAllAsync(
            CancellationToken cancellation = default,
            params Expression<Func<T, object>>[] includes)
            => await ApplyIncludes(includes).ToListAsync(cancellation);

        public async Task<List<T>> FindAsync(
            Expression<Func<T, bool>> predicate,
            CancellationToken cancellation = default,
            params Expression<Func<T, object>>[] includes)
            => await ApplyIncludes(includes).Where(predicate).ToListAsync(cancellation);

        // ترتيب ثابت بالـ Primary Key عشان الصفحات متتلخبطش
        private IQueryable<T> OrderByKey(IQueryable<T> query)
        {
            var key = _context.Model.FindEntityType(typeof(T))!.FindPrimaryKey()!.Properties[0].Name;
            return query.OrderBy(e => EF.Property<object>(e, key));
        }
        /// <summary>
        /// استرجاع جميع السجلات مع التقسيم إلى صفحات، مرتبة بالمفتاح الأساسي.
        /// </summary>
        /// <param name="pageNumber">رقم الصفحة (يبدأ من 1).</param>
        /// <param name="pageSize">عدد العناصر في الصفحة (الحد الأقصى 500).</param>
        /// <param name="cancellationToken">رمز إلغاء العملية.</param>
        /// <param name="includes">العلاقات المطلوب تحميلها.</param>
        public async Task<PagedResult<T>> GetAllAsync(
            int pageNumber,
            int pageSize,
            CancellationToken cancellationToken = default,
            params Expression<Func<T, object>>[] includes)
        {
            var countQuery = _dbSet.AsNoTracking();
            var dataQuery = OrderByPrimaryKey(ApplyIncludes(includes).AsNoTracking());
            // في GetAllAsync المرقمة
            return await OrderByKey(ApplyIncludes(includes).AsNoTracking()).ToPagedResultAsync(pageNumber, pageSize, cancellationToken);
        }

        /// <summary>
        /// البحث بشرط مع التقسيم إلى صفحات، مرتبة بالمفتاح الأساسي.
        /// </summary>
        public async Task<PagedResult<T>> FindAsync(
            int pageNumber,
            int pageSize,
            Expression<Func<T, bool>> predicate,
            CancellationToken cancellationToken = default,
            params Expression<Func<T, object>>[] includes)
        {
            var countQuery = _dbSet.AsNoTracking().Where(predicate);
            var dataQuery = OrderByPrimaryKey(
                ApplyIncludes(includes).AsNoTracking().Where(predicate));
            // في FindAsync المرقمة
            return await OrderByKey(ApplyIncludes(includes).AsNoTracking().Where(predicate)).ToPagedResultAsync(pageNumber, pageSize, cancellationToken);
        }

        public async Task<T?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
            => await _dbSet.FindAsync(new object[] { id }, cancellationToken);

        public async Task<T?> GetBySlugAsync(string slug, CancellationToken cancellationToken = default)
            => await _dbSet.FindAsync(new object[] { slug }, cancellationToken);

        public async Task<T?> GetByExpretionAsync(
            Expression<Func<T, bool>> predicate,
            CancellationToken cancellationToken = default,
            params Expression<Func<T, object>>[] includes)
            => await ApplyIncludes(includes).FirstOrDefaultAsync(predicate, cancellationToken);

        public async Task<T?> Unique(string slug, CancellationToken cancellationToken = default)
        {
            if (_context.Model.FindEntityType(typeof(T))?.FindProperty("Slug") is null)
                throw new InvalidOperationException($"{typeof(T).Name} لا يحتوي على خاصية Slug.");

            return await _dbSet.FirstOrDefaultAsync(
                e => EF.Property<string>(e, "Slug") == slug,
                cancellationToken);
        }

        public async Task<bool> ExistsAsync(
            Expression<Func<T, bool>> predicate,
            CancellationToken cancellationToken = default)
            => await _dbSet.AnyAsync(predicate, cancellationToken);

        public async Task AddAsync(T entity, CancellationToken cancellationToken = default)
            => await _dbSet.AddAsync(entity, cancellationToken);

        public async Task AddAsync(IEnumerable<T> entity, CancellationToken cancellationToken = default)
            => await _dbSet.AddRangeAsync(entity, cancellationToken);

        public void Update(T entity)
        {
            // الكيان المتتبع تغييراته بتتحسب تلقائيا عند الحفظ
            if (_context.Entry(entity).State == EntityState.Detached)
                _dbSet.Update(entity);
        }

        public void Delete(T entity) => _dbSet.Remove(entity);

        public void Delete(IEnumerable<T> entities) => _dbSet.RemoveRange(entities);

        // KPIs
        public async Task<decimal> SumAsync(
            Expression<Func<T, decimal>> selector,
            Expression<Func<T, bool>> predicate,
            CancellationToken cancellationToken = default)
            => await _dbSet.Where(predicate).SumAsync(selector, cancellationToken);
        public async Task<decimal> SumAsync(
            Expression<Func<T, decimal>> selector,
            CancellationToken cancellationToken = default)
            => await _dbSet.SumAsync(selector, cancellationToken);
        public async Task<decimal> MinAsync(
            Expression<Func<T, decimal>> selector,
            Expression<Func<T, bool>> predicate,
            CancellationToken cancellationToken = default)
            => await NullableValues(selector, predicate).MinAsync(cancellationToken) ?? 0m;

        public async Task<decimal> MaxAsync(
            Expression<Func<T, decimal>> selector,
            Expression<Func<T, bool>> predicate,
            CancellationToken cancellationToken = default)
            => await NullableValues(selector, predicate).MaxAsync(cancellationToken) ?? 0m;

        public async Task<decimal> AverageAsync(
            Expression<Func<T, decimal>> selector,
            Expression<Func<T, bool>> predicate,
            CancellationToken cancellationToken = default)
            => await NullableValues(selector, predicate).AverageAsync(cancellationToken) ?? 0m;

        public async Task<int> CountAsync(
            Expression<Func<T, bool>> predicate,
            CancellationToken cancellationToken = default)
            => await _dbSet.CountAsync(predicate, cancellationToken);
        public async Task<int> CountAsync(
            CancellationToken cancellationToken = default)
            => await _dbSet.CountAsync(cancellationToken);
        // تحويل القيم إلى decimal? عشان النتيجة الفاضية ترجع null بدل exception
        private IQueryable<decimal?> NullableValues(
            Expression<Func<T, decimal>> selector,
            Expression<Func<T, bool>> predicate)
            => _dbSet.Where(predicate).Select(selector).Select(x => (decimal?)x);

        private IQueryable<T> ApplyIncludes(params Expression<Func<T, object>>[] includes)
        {
            IQueryable<T> query = _dbSet;

            foreach (var include in includes)
                query = query.Include(include);

            return query;
        }

        // ترتيب ثابت ضروري عشان Skip/Take يرجعوا صفحات صحيحة
        private IQueryable<T> OrderByPrimaryKey(IQueryable<T> query)
        {
            var key = _context.Model.FindEntityType(typeof(T))?.FindPrimaryKey();
            if (key is null)
                return query;

            IOrderedQueryable<T>? ordered = null;
            foreach (var property in key.Properties)
            {
                var name = property.Name;
                ordered = ordered is null
                    ? query.OrderBy(e => EF.Property<object>(e, name))
                    : ordered.ThenBy(e => EF.Property<object>(e, name));
            }

            return ordered ?? query;
        }
    }
}