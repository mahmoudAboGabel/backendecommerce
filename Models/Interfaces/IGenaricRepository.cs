namespace CommerceShop.Models.Interfaces
{
    public interface IGenaricRepository<T> where T : class
    {
        Task<PagedResult<T>> GetAllAsync(
            int pageNumber,
            int pageSize,
            CancellationToken cancellationToken = default,
            params Expression<Func<T, object>>[] includes);
        Task<T> GetByIdAsync(int id, CancellationToken cancellationToken = default);
        Task<T> GetByIdAsync(string id, CancellationToken cancellationToken = default);
        Task AddAsync(T entity, CancellationToken cancellationToken = default);
        Task AddAsync(IEnumerable<T> entity, CancellationToken cancellationToken = default);
        Task<bool> ExistsAsync(
            Expression<Func<T, bool>> predicate,
            CancellationToken cancellationToken = default);
        Task<T?> GetByExpretionAsync(
            Expression<Func<T, bool>> predicate,
            params Expression<Func<T, object>>[] includes);
        Task<T?> GetByExpretionAsync(
            Expression<Func<T, bool>> predicate,
            CancellationToken cancellationToken,
            params Expression<Func<T, object>>[] includes);
        void Update(T entity);
        void Delete(T entity);
        void Delete(IEnumerable<T> entities);
        // جلب مجموعة من البيانات بناء على شرط معين
        Task<PagedResult<T>> FindAsync(
             int pageNumber,
             int pageSize,
             Expression<Func<T, bool>> predicate,
             CancellationToken cancellationToken = default,
             params Expression<Func<T, object>>[] includes);

        Task<T?> Unique(string slug, CancellationToken cancellationToken = default);
        // kpis
        Task<int> CountAsync(
            Expression<Func<T, bool>> predicate,
            CancellationToken cancellationToken = default);
        Task<int> CountAsync(CancellationToken cancellationToken = default);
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
        Task<decimal> SumAsync(
            Expression<Func<T, decimal>> selector,
            Expression<Func<T, bool>> predicate,
            CancellationToken cancellationToken = default);
        Task<decimal> SumAsync(
            Expression<Func<T, decimal>> selector,
            CancellationToken cancellationToken = default);
    }
}
