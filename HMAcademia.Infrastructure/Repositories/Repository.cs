using HMAcademia.Domain.Interfaces;
using HMAcademia.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace HMAcademia.Infrastructure.Repositories;

public class Repository<T> : IRepository<T> where T : class
{
    protected readonly HMAcademiaDbContext _context;
    protected readonly DbSet<T> _dbSet;

    public Repository(HMAcademiaDbContext context)
    {
        _context = context;
        _dbSet = context.Set<T>();
    }

    public async Task<IEnumerable<T>> GetAllAsync()
    {
        return await _dbSet.ToListAsync();
    }

    public async Task<T?> GetByIdAsync(Guid id)
    {
        return await _dbSet.FindAsync(id);
    }

    public async Task AddAsync(T entity)
    {
        await _dbSet.AddAsync(entity);
    }

    public async Task UpdateAsync(T entity)
    {
        _dbSet.Update(entity);
        await Task.CompletedTask;
    }

    public async Task DeleteAsync(Guid id)
    {
        var entity = await GetByIdAsync(id);
        if (entity != null)
        {
            _dbSet.Remove(entity);
        }
    }
}
