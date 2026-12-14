using System.Linq.Expressions;

namespace LibraryMS.Repoistories
{
    public class Repository<T> : IRepository<T> where T : class
    {
        protected readonly ApplicationDbContext _Context;
        protected readonly DbSet<T> _dbSet;
        protected readonly ILogger<Repository<T>> _logger;
        public Repository(ApplicationDbContext context, ILogger<Repository<T>> logger)
        {
            _Context = context;
            _dbSet = context.Set<T>();
            _logger = logger;
        }
        public async Task AddRangeAsync(IEnumerable<T> entities, CancellationToken cancellationToken = default)
        {
            //foreach (var entity in entities)
            //{
            //  await  _dbSet.AddAsync(entity, cancellationToken);
            //}

            await _dbSet.AddRangeAsync(entities, cancellationToken);
        }

        public async Task<int> CommitChangesAsync(CancellationToken cancellationToken = default)
        {
            try
            {
                return await _Context.SaveChangesAsync(cancellationToken);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "An error occurred while saving changes to the database.");
                return 0;
            }
        }

        public async Task CreateAsync(T entity, CancellationToken cancellationToken = default)
        {
            await _dbSet.AddAsync(entity, cancellationToken);
        }

        public void Delete(T entity)
        {
            _dbSet.Remove(entity);
        }

        public void DeleteRange(IEnumerable<T> entities)
        {
           
               _dbSet.RemoveRange(entities);
            
        }

        public async Task<IEnumerable<T>> GetAllAsync(Expression<Func<T, bool>>? filter = null, CancellationToken cancellationToken = default, bool Tracked = true, Func<IQueryable<T>, IQueryable<T>>? includes = null)
        {
            var query = _dbSet.AsQueryable();

            if(filter != null)
            {
                query = query.Where(filter);
            }

            if (includes != null)
            {
                query = includes(query);
            }
            if (!Tracked)
            {
                query = query.AsNoTracking();
            }

            return await query.ToListAsync(cancellationToken);
        }

        public async Task<T?> GetOneAsync(Expression<Func<T, bool>>? filter = null, CancellationToken cancellationToken = default, bool Tracked = true, Func<IQueryable<T>, IQueryable<T>>? includes = null)
        {
            var query = _dbSet.AsQueryable();

            if(filter != null)
            {
                query = query.Where(filter);
            }

            if (includes != null)
            {
                query = includes(query);
            }
            if (!Tracked)
            {
                query = query.AsNoTracking();
            }

            return await query.SingleOrDefaultAsync(cancellationToken);
        }

        public void Update(T entity)
        {
            _dbSet.Update(entity);
        }
    }

}
