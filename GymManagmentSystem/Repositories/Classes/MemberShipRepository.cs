using Microsoft.EntityFrameworkCore;
using MVC05.Contexts;
using MVC05.Enteties;
using MVC05.Repositories.Interfaces;
using System.Linq.Expressions;

namespace MVC05.Repositories.Classes
{
    public class MemberShipRepository :GenericRepository<MemberShip>, IMemberShipRepository
    {
        private readonly GymDbContext _dbContext;

        public MemberShipRepository(GymDbContext dbContext):base(dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<IEnumerable<MemberShip>> GetAllMemberShipsWithMemberAndPlanAsync(Expression<Func<MemberShip, bool>>? predicate = null, CancellationToken ct = default)
        {
         return predicate is null ?
                 await _dbContext.memberShips.AsNoTracking().Include(d=>d.plan).Include(d=>d.member).ToListAsync(ct)
         : await _dbContext.memberShips.AsNoTracking().Include(d => d.plan).Include(d => d.member).Where(predicate).ToListAsync(ct);

        }

        public async Task<DateTime?> GetLatestEndDateAsync(int memberid, DateTime now, CancellationToken ct = default)
        {
          return await  _dbContext.memberShips.Where(m => m.memberId == memberid && m.EndDate > now).MaxAsync(m=>(DateTime?)m.EndDate,ct);
        }
    }
}
