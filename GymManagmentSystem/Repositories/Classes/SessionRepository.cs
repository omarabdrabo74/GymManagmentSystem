using Microsoft.EntityFrameworkCore;
using MVC05.Contexts;
using MVC05.Enteties;
using MVC05.Repositories.Classes;
using MVC06.Repositories.Interfaces;
using System.Linq.Expressions;

namespace MVC06.Repositories.Classes
{
    public class SessionRepository:GenericRepository<Session>, ISessionRepository
    {
        private readonly GymDbContext _dbContext;

        public SessionRepository(GymDbContext dbContext) : base(dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<IEnumerable<Session>> GetAllSessionsWithTrainerAsync(Expression<Func<Session, bool>>? predicate = null, CancellationToken ct = default)
        {
            var query = _dbContext.sessions.AsNoTracking().Include(S => S.trainer).AsQueryable();

            if (predicate is not null)
                query = query.Where(predicate);

            return await query.OrderBy(S => S.StartDate).ToListAsync(ct);
        }

        public async Task<Session?> GetSessionWithTrainerAsync(int id, CancellationToken ct = default)
        {
            return await _dbContext.sessions
                .AsNoTracking()
                .Include(S => S.trainer)
                .FirstOrDefaultAsync(S => S.Id == id, ct);
        }

        public async Task<bool> HasOverlappingSessionAsync(int trainerId, DateTime start, DateTime end, int? excludeSessionId = null, CancellationToken ct = default)
        {
            // Two time ranges overlap when: existing.Start < new.End  AND  new.Start < existing.End
            return await _dbContext.sessions.AnyAsync(S =>
                S.trainerId == trainerId
                && (excludeSessionId == null || S.Id != excludeSessionId)
                && S.StartDate < end
                && start < S.EndDate, ct);
        }
    }
}
