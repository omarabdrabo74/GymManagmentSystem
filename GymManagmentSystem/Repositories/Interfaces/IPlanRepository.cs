using MVC05.Enteties;
using System.Linq.Expressions;

namespace MVC05.Repositories.Interfaces
{
    public interface IPlanRepository:IGenericRepository<Plan>
    {

        Task<IEnumerable<Plan>> GetAllAsync(
         Expression<Func<Plan, bool>>? predicate,
         CancellationToken ct = default
     );
    }
}
