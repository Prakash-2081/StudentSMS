using Application.IRepositories.Common;
using Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories.Common
{
    public class Repository<T> : IRepository<T> where T : class
    {
        private readonly ApplicationDbContext _context;
        private readonly DbSet<T> _dbSet;
        public Repository(ApplicationDbContext context)
        {
            _context= context;
            _dbSet = _context.Set<T>();
        }
        public async Task<T> AddAsync(T entity)
        {
            try
            {
                await _dbSet.AddAsync(entity);
                await _context.SaveChangesAsync();
                return entity;
            }
            catch(Exception ex)
            {
                throw;
            }
        }

        public async Task<bool> DeleteAsync(Guid id)
        {
            try
            {
                var entity = await _dbSet.FindAsync(id);

                if (entity == null) 
                return false;

                _dbSet.Remove(entity);
                await _context.SaveChangesAsync();
                return true;
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        public async Task<IEnumerable<T>> GetAllAsync()
        {
                var entities = await _dbSet.ToListAsync();
                return entities;
        }

        public async Task<T> UpdateAsync(T entity)
        {
                _dbSet.Update(entity);
                await _context.SaveChangesAsync();
                return entity;
        }
        public async Task<T> GetByIdAsync(Guid id)
        {
            var entity=await _dbSet.FindAsync(id);
            if(entity == null)
            {
                throw new Exception($"A entity with {id} not found");
            }
             return entity;
        }
    }
}
