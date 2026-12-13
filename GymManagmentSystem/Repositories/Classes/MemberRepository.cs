using Microsoft.EntityFrameworkCore;
using MVC05.Contexts;
using MVC05.Enteties;
using MVC05.Repositories.Interfaces;
using System.Linq.Expressions;

namespace MVC05.Repositories.Classes
{
    public class MemberRepository : GenericRepository<Member>, IMemberRepository
    {
        
        private readonly GymDbContext _dbContext;

        public MemberRepository(GymDbContext dbContext):base(dbContext) 
        {
        
            _dbContext = dbContext;
        }

        public async Task<Member?> GetMemberWithCuurentOrUpComingMemberShipAsync(int memberId, DateTime now, CancellationToken ct = default)
        {
         return await   _dbContext.Members
                .AsNoTracking()
                .Include(m => m.plans.Where(mp => mp.EndDate > now)
                .OrderBy(mp => mp.StartDate).Take(1))
                .ThenInclude(mp=>mp.plan)
                .FirstOrDefaultAsync(m=>m.Id==memberId,ct);
        }

        public async Task<string?> GetPhotoAsync(int memberId, CancellationToken ct = default)
        {
         return await   _dbContext.Members.AsNoTracking().Where(m => m.Id == memberId).Select(m => m.Photo).FirstOrDefaultAsync();
        }
    }
}
