using Microsoft.EntityFrameworkCore;
using MVC05.Contexts;
using MVC05.Enteties;
using MVC05.Repositories.Interfaces;

namespace MVC05.Repositories.Classes
{
    public class TrainerRepository:GenericRepository<Trainer>,ITrainerRepository
    {
        private readonly GymDbContext _dbContext;

        public TrainerRepository(GymDbContext dbContext):base(dbContext) 
        {
            _dbContext = dbContext;
        }

        public async Task<bool> HasSessionsAsync(int id, CancellationToken ct = default)
        {
        return await  _dbContext.sessions.AnyAsync(t=>t.trainerId== id,ct);
        }
    }
}
