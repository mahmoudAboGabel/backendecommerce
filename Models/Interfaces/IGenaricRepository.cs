// حافظ على أي using خاصة بمشروعك (PagedResult)
namespace CommerceShop.Models.Interfaces
{
    public interface IGenaricRepository<T> where T : class
    {
        // كل البيانات من غير ترقيم (للـ dropdowns والعمليات الداخلية)
        Task<List<T>> GetAllAsync(
            CancellationToken cancellation,
            params Expression<Func<T, object>>[] includes);

        // كل السجلات المطابقة (مهم للحذف عشان ميتمسحش أول 10 بس)
        Task<List<T>> FindAsync(
            Expression<Func<T, bool>> predicate,
            CancellationToken cancellation,
            params Expression<Func<T, object>>[] includes);

        Task<PagedResult<T>> GetAllAsync(
            int pageNumber,
            int pageSize,
            CancellationToken cancellationToken = default,
            params Expression<Func<T, object>>[] includes);

        // جلب مجموعة من البيانات بناء على شرط معين
        Task<PagedResult<T>> FindAsync(
            int pageNumber,
            int pageSize,
            Expression<Func<T, bool>> predicate,
            CancellationToken cancellationToken = default,
            params Expression<Func<T, object>>[] includes);

        Task<T?> GetByIdAsync(int id, CancellationToken cancellationToken = default);
        Task<T?> GetBySlugAsync(string slug, CancellationToken cancellationToken = default);

        Task<T?> GetByExpretionAsync(
            Expression<Func<T, bool>> predicate,
            CancellationToken cancellationToken = default,
            params Expression<Func<T, object>>[] includes);

        Task<T?> Unique(string slug, CancellationToken cancellationToken = default);

        Task<bool> ExistsAsync(
            Expression<Func<T, bool>> predicate,
            CancellationToken cancellationToken = default);

        Task AddAsync(T entity, CancellationToken cancellationToken = default);
        Task AddAsync(IEnumerable<T> entity, CancellationToken cancellationToken = default);
        void Update(T entity);
        void Delete(T entity);
        void Delete(IEnumerable<T> entities);

        // KPIs
        Task<decimal> SumAsync(
            Expression<Func<T, decimal>> selector,
            Expression<Func<T, bool>> predicate,
            CancellationToken cancellationToken = default);
        Task<decimal> SumAsync(
            Expression<Func<T, decimal>> selector,
            CancellationToken cancellationToken = default);
        Task<decimal> AverageAsync(
            Expression<Func<T, decimal>> selector,
            Expression<Func<T, bool>> predicate,
            CancellationToken cancellationToken = default);
        Task<decimal> MaxAsync(
            Expression<Func<T, decimal>> selector,
            Expression<Func<T, bool>> predicate,
            CancellationToken cancellationToken = default);
        Task<decimal> MinAsync(
            Expression<Func<T, decimal>> selector,
            Expression<Func<T, bool>> predicate,
            CancellationToken cancellationToken = default);
        Task<int> CountAsync(
            Expression<Func<T, bool>> predicate,
            CancellationToken cancellationToken = default);
        Task<int> CountAsync(
            CancellationToken cancellationToken = default);
    }
}