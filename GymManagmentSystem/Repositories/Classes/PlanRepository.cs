using Microsoft.EntityFrameworkCore;
using MVC05.Contexts;
using MVC05.Enteties;
using MVC05.Repositories.Interfaces;
using System.Linq.Expressions;

namespace MVC05.Repositories.Classes
{
    public class PlanRepository :GenericRepository<Plan>, IPlanRepository
    {
        private readonly GymDbContext _dbContext;
        public PlanRepository(GymDbContext dbcontext):base(dbcontext)//clr will inject object from gymdbcontext 
        {
            _dbContext = dbcontext;
        }

        public async Task<IEnumerable<Plan>> GetAllAsync(Expression<Func<Plan, bool>>? predicate, CancellationToken ct = default)
        {
          return predicate is null ?
                await _dbContext.Plans.AsNoTracking().ToListAsync(ct) :
                await _dbContext.Plans.AsNoTracking().Where(predicate).ToListAsync(ct);
        }
    }
}
