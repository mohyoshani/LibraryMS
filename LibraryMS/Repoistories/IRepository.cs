using System.Linq.Expressions;

namespace LibraryMS.Repoistories
{
    public interface IRepository<T> where T : class
    {
        public void Delete(T entity);
        public void Update(T entity);
        public Task CreateAsync(T entity , CancellationToken cancellationToken= default);

        public Task<T?> GetOneAsync(Expression<Func<T, bool>> ?filter = null 
             , CancellationToken cancellationToken = default , bool Tracked = true 
            ,Func<IQueryable<T>, IQueryable<T>>? includes = null);

        public Task<IEnumerable<T>> GetAllAsync(Expression<Func<T, bool>>? filter = null
            , CancellationToken cancellationToken = default, bool Tracked = true
            , Func<IQueryable<T>, IQueryable<T>>? includes = null);

        public Task<int> CommitChangesAsync(CancellationToken cancellationToken = default);

        public Task AddRangeAsync(IEnumerable<T> entities, CancellationToken cancellationToken = default);
        public void DeleteRange(IEnumerable<T> entities);
    }
}
