using MVC05.Enteties;
using System.Linq.Expressions;

namespace MVC05.Repositories.Interfaces
{
    public interface IGenericRepository<TEntity> where TEntity : BaseEntity
    {
        Task<IEnumerable<TEntity>> GetAllAsync(CancellationToken ct = default);
        Task<TEntity?> GetByIdAsync(int id, CancellationToken ct = default);
        Task<int> AddAsync(TEntity Entity, CancellationToken ct = default);
        Task<int> UpdateAsync(TEntity entity,CancellationToken ct = default);
        Task<int> DeleteAsync(TEntity Entity, CancellationToken ct = default);
        Task<bool> AnyAsync(Expression<Func<TEntity, bool>> predicate, CancellationToken ct = default);
        Task<TEntity?> FirstOrDefaultAsync(Expression<Func<TEntity, bool>> predicate, bool tracking = false, CancellationToken ct = default);
        Task<int> CountAsync(Expression<Func<TEntity, bool>>?predicate, CancellationToken ct = default);
    }
}
