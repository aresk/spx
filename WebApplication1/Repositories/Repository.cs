/*using Microsoft.EntityFrameworkCore;
using SpreeXp.API.Data;

namespace SpreeXp.API.Repositories
{
    public class Repository<T> : IRepository<T> where T : class
    {
        private readonly List<T> _dataStore = new(); // Replace with actual data source
        private readonly SpreeXpDbContext _dbContext;
        private readonly DbSet<T> _dbSet;
        public Repository(SpreeXpDbContext dbContext)
        {
            _dbContext = dbContext;
            _dbSet = _dbContext.Set<T>();
        }

        public async Task<List<T>> GetAllAsync()
        {
            return await Task.FromResult(_dataStore);
        }

        public async Task<T?> GetByIdAsync(int id)
        {
            // Assume you have a way to get by id. This is a simplified example.
            var item = _dataStore.FirstOrDefault(); // Replace with actual id-based lookup

            //return await _dbContext.FirstOrDefaultAsync(x => x.Id == id);

            return await Task.FromResult(item);
        }

        public async Task<T> CreateAsync(T entity)
        {
            _dataStore.Add(entity);
            return await Task.FromResult(entity);
        }

        public async Task<T?> UpdateAsync(T entity)
        {
            // Simplified for example. Implement actual update logic.
            return await Task.FromResult(entity);
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var currentSchool = await _dataStore.FirstOrDefault(x => x. == id);

            // Simplified for example. Implement actual delete logic.
            return await Task.FromResult(true);
        }
    }

}
*/
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using SpreeXp.API.Repositories.Interfaces;

public class Repository<T> : IRepository<T> where T : class
{
    private readonly DbContext _context;
    private readonly DbSet<T> _dbSet;

    public Repository(DbContext context)
    {
        _context = context;
        _dbSet = context.Set<T>();
    }

    public async Task<List<T>> GetAllAsync()
    {
        return await _dbSet.ToListAsync();
    }

    public async Task<T?> GetByIdAsync(int id)
    {
        // Note: Assumes entities have a property `Id` of type `int`.
        // For other types or custom ID properties, adjust the method accordingly.
        return await _dbSet.FindAsync(id);
    }

    public async Task<T> CreateAsync(T entity)
    {
        _dbSet.Add(entity);
        await _context.SaveChangesAsync();
        return entity;
    }

    public async Task<T?> UpdateAsync(T entity)
    {
        _dbSet.Update(entity);
        await _context.SaveChangesAsync();
        return entity;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var entity = await _dbSet.FindAsync(id);
        if (entity == null) return false;

        _dbSet.Remove(entity);
        await _context.SaveChangesAsync();
        return true;
    }
}
