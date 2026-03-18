namespace Tipitaka.Data;
internal class GenericRepository<T> : IGenericRepository<T> where T : class
{
    protected readonly AppDbContext _context;
    protected readonly DbSet<T> _dbSet;
    public GenericRepository(AppDbContext context)
    {
        _context = context;
        _dbSet = _context.Set<T>();
    }

    public Task AddAsync(T entity)
    {
        return _dbSet.AddAsync(entity).AsTask();
    }

    public Task DeleteAsync(T entity)
    {
        return Task.Run(() => _dbSet.Remove(entity));
    }

    public async Task<IEnumerable<T>> GetAllAsync()
    {
        return await _dbSet.ToListAsync();
    }

    public Task<T?> GetByIdAsync(int id)
    {
        return _dbSet.FindAsync(id).AsTask();
    }

    public Task UpdateAsync(T entity)
    {
        return Task.Run(() => _dbSet.Update(entity));
    }
}
