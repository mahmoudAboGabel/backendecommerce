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

        /// <summary>
        /// استرجاع جميع السجلات مع دعم التقسيم إلى صفحات (Pagination).
        /// </summary>
        /// <param name="pageNumber">رقم الصفحة المطلوبة (يبدأ من 1).</param>
        /// <param name="pageSize">عدد العناصر في الصفحة الواحدة (الحد الأقصى 500).</param>
        /// <param name="cancellationToken">رمز إلغاء العملية غير المتزامنة.</param>
        /// <param name="includes">العلاقات المرتبطة المطلوب تحميلها (Eager Loading).</param>
        /// <returns>نتيجة مقسمة إلى صفحات تحتوي على العناصر وبيانات الترقيم.</returns>
        public async Task<PagedResult<T>> GetAllAsync(
            int pageNumber,
            int pageSize,
            CancellationToken cancellationToken = default,
            params Expression<Func<T, object>>[] includes)
        {
            // حساب إجمالي السجلات في الجدول بدون تحميل العلاقات أو تتبع الكيانات
            var countQuery = _dbSet.AsNoTracking();

            // بناء استعلام جلب البيانات مع العلاقات المرتبطة
            var dataQuery = ApplyIncludes(includes).AsNoTracking();

            return await BuildPagedResultAsync(countQuery, dataQuery, pageNumber, pageSize, cancellationToken);
        }

        public async Task<T> GetByIdAsync(int id, CancellationToken cancellationToken = default)
        {
            return (await _dbSet.FindAsync(new object[] { id }, cancellationToken))!;
        }
        public async Task<T> GetByIdAsync(string id, CancellationToken cancellationToken = default)
        {
            return (await _dbSet.FindAsync(new object[] { id }, cancellationToken))!;
        }

        public Task<T?> GetByExpretionAsync(
            Expression<Func<T, bool>> predicate,
            params Expression<Func<T, object>>[] includes)
            => GetByExpretionAsync(predicate, default, includes);

        public async Task<T?> GetByExpretionAsync(
            Expression<Func<T, bool>> predicate,
            CancellationToken cancellationToken,
            params Expression<Func<T, object>>[] includes)
        {
            return await ApplyIncludes(includes)
                .FirstOrDefaultAsync(predicate, cancellationToken);
        }

        public async Task AddAsync(T entity, CancellationToken cancellationToken = default)
        {
            await _dbSet.AddAsync(entity, cancellationToken);
        }
        public async Task AddAsync(IEnumerable<T> entity, CancellationToken cancellationToken = default)
        {
            await _dbSet.AddRangeAsync(entity, cancellationToken);
        }
        public async Task<bool> ExistsAsync(
            Expression<Func<T, bool>> predicate,
            CancellationToken cancellationToken = default)
        {
            return await _dbSet.AnyAsync(predicate, cancellationToken);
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
        /// <summary>
        /// البحث عن سجلات مطابقة لشرط محدد مع دعم التقسيم إلى صفحات (Pagination).
        /// </summary>
        /// <param name="pageNumber">رقم الصفحة المطلوبة (يبدأ من 1).</param>
        /// <param name="pageSize">عدد العناصر في الصفحة الواحدة (الحد الأقصى 500).</param>
        /// <param name="predicate">شرط البحث والتصفية.</param>
        /// <param name="cancellationToken">رمز إلغاء العملية غير المتزامنة.</param>
        /// <param name="includes">العلاقات المرتبطة المطلوب تحميلها (Eager Loading).</param>
        /// <returns>نتيجة مقسمة إلى صفحات تحتوي على العناصر وبيانات الترقيم.</returns>
        public async Task<PagedResult<T>> FindAsync(
            int pageNumber,
            int pageSize,
            Expression<Func<T, bool>> predicate,
            CancellationToken cancellationToken = default,
            params Expression<Func<T, object>>[] includes)
        {
            // حساب إجمالي السجلات المطابقة للشرط بدون تحميل العلاقات أو تتبع الكيانات
            var countQuery = _dbSet
                .AsNoTracking()
                .Where(predicate);

            // بناء استعلام جلب البيانات مع العلاقات المرتبطة والفلترة
            var dataQuery = ApplyIncludes(includes)
                .AsNoTracking()
                .Where(predicate);

            return await BuildPagedResultAsync(countQuery, dataQuery, pageNumber, pageSize, cancellationToken);
        }
        /// <summary>
        /// يطبق عبارات Include المطلوبة على _dbSet لتحميل العلاقات المرتبطة.
        /// </summary>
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

        public async Task<T?> Unique(string slug, CancellationToken cancellationToken = default)
        {
            var entity = await GetByExpretionAsync(
                e => EF.Property<string>(e, "Slug") == slug,
                cancellationToken
            );
            return entity;
        }
        /// <summary>
        /// دالة مساعدة لتنفيذ الترقيم وحساب عدد الصفحات وإرجاع PagedResult بأمان.
        /// </summary>
        private static async Task<PagedResult<T>> BuildPagedResultAsync(
            IQueryable<T> countQuery,
            IQueryable<T> dataQuery,
            int pageNumber,
            int pageSize,
            CancellationToken cancellationToken)
        {
            // ضبط رقم الصفحة وحجمها لتجنب القيم غير الصالحة أو الأحجام الكبيرة جداً
            pageNumber = pageNumber < 1 ? 1 : pageNumber;
            pageSize = pageSize is < 1 or > 500 ? 10 : pageSize;

            // جلب العدد الإجمالي من قاعدة البيانات
            var totalCount = await countQuery.CountAsync(cancellationToken);

            // جلب عناصر الصفحة المطلوبة فقط
            var items = await dataQuery
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync(cancellationToken);

            // حساب إجمالي عدد الصفحات
            var totalPages = totalCount == 0
                ? 0
                : (int)Math.Ceiling(totalCount / (double)pageSize);

            return new PagedResult<T>
            {
                Items = items,
                PageNumber = pageNumber,
                PageSize = pageSize,
                TotalCount = totalCount,
                TotalPages = totalPages
            };
        }
        // Kpis
        public async Task<decimal> SumAsync(
            Expression<Func<T, decimal>> selector,
            Expression<Func<T, bool>> predicate,
            CancellationToken cancellationToken = default)
        {
            return await _dbSet
                .Where(predicate)
                .SumAsync(selector, cancellationToken);
        }
        public async Task<decimal> SumAsync(
            Expression<Func<T, decimal>> selector,
            CancellationToken cancellationToken = default)
        {
            return await _dbSet
                .SumAsync(selector, cancellationToken);
        }
        public async Task<decimal> MinAsync(
            Expression<Func<T, decimal>> selector,
            Expression<Func<T, bool>> predicate,
            CancellationToken cancellationToken = default)
        {
            return await _dbSet
                .Where(predicate)
                .MinAsync(selector, cancellationToken);
        }
        public async Task<decimal> MaxAsync(
            Expression<Func<T, decimal>> selector,
            Expression<Func<T, bool>> predicate,
            CancellationToken cancellationToken = default)
        {
            return await _dbSet
                .Where(predicate)
                .MaxAsync(selector, cancellationToken);
        }
        public async Task<decimal> AverageAsync(
            Expression<Func<T, decimal>> selector,
            Expression<Func<T, bool>> predicate,
            CancellationToken cancellationToken = default)
        {
            return await _dbSet
                .Where(predicate)
                .AverageAsync(selector, cancellationToken);
        }
        public async Task<int> CountAsync(
            Expression<Func<T, bool>> predicate,
            CancellationToken cancellationToken = default)
        {
            return await _dbSet
                .CountAsync(predicate, cancellationToken);
        }
        public async Task<int> CountAsync(CancellationToken cancellationToken = default)
        {
            return await _dbSet
                .CountAsync(cancellationToken);
        }
    }
}
