using Microsoft.EntityFrameworkCore;
using MVC05.Contexts;
using MVC05.Enteties;
using MVC05.Repositories.Interfaces;
using System.Linq.Expressions;

namespace MVC05.Repositories.Classes
{
    public class GenericRepository<TEntity> : IGenericRepository<TEntity> where TEntity : BaseEntity
    {
        private readonly GymDbContext _dbContext;

        public GenericRepository(GymDbContext dbContext)
        {
            _dbContext = dbContext;
        }
        public async Task<IEnumerable<TEntity>> GetAllAsync(CancellationToken ct = default)
        {
            return await _dbContext.Set<TEntity>().AsNoTracking().ToListAsync(ct);
  
                 
             
        }

        public async Task<TEntity?> GetByIdAsync(int id, CancellationToken ct = default)
        {
          return await _dbContext.Set<TEntity>().FindAsync(id, ct);
        }
      

     
        public async Task<int> AddAsync(TEntity Entity, CancellationToken ct = default)
        {
           _dbContext.Set<TEntity>().Add(Entity);
           return await SaveAsync(ct);
        }
        public async Task<int> UpdateAsync(TEntity entity,CancellationToken ct = default)
        {
            return await SaveAsync(ct);
        }

        public async Task<int> DeleteAsync(TEntity Entity, CancellationToken ct = default)
        {
            _dbContext.Set<TEntity>().Remove(Entity);
            return await SaveAsync(ct);
        }
        public async Task<bool> AnyAsync(Expression<Func<TEntity, bool>> predicate, CancellationToken ct = default)
        {
            return await _dbContext.Set<TEntity>().AnyAsync(predicate, ct);
        }

        public async Task<TEntity?> FirstOrDefaultAsync(Expression<Func<TEntity, bool>> predicate, bool tracking = false, CancellationToken ct = default)
        {
            return tracking ? await _dbContext.Set<TEntity>().FirstOrDefaultAsync(predicate, ct) :
             await _dbContext.Set<TEntity>().AsNoTracking().FirstOrDefaultAsync(predicate, ct);
        }

        private async Task<int> SaveAsync(CancellationToken ct = default)
        {
            try
            {
                return await _dbContext.SaveChangesAsync(ct);
            }
            catch (DbUpdateException ex)
            {
                Console.WriteLine(ex);
                return 0;
            }
        }

        public async Task<int> CountAsync(Expression<Func<TEntity, bool>>? predicate, CancellationToken ct = default)
        {
    return predicate is null ?  await   _dbContext.Set<TEntity>().CountAsync(ct):
                await _dbContext.Set<TEntity>().CountAsync(predicate, ct);
        }
    }
}
