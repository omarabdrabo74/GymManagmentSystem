using AutoMapper;
using MVC05.Enteties;
using MVC05.Repositories.Interfaces;
using MVC06.Repositories.Interfaces;
using MVC06.Services.Interfaces;
using MVC06.ViewModels.Sessions;

namespace MVC06.Services.Classes
{
    public class SessionService: ISessionService
    {
        private readonly ISessionRepository _sessionRepository;
        private readonly ITrainerRepository _trainerRepository;
        private readonly IMapper _mapper;

        public SessionService(ISessionRepository sessionRepository, ITrainerRepository trainerRepository, IMapper mapper)
        {
            _sessionRepository = sessionRepository;
            _trainerRepository = trainerRepository;
            _mapper = mapper;
        }

        public async Task<IEnumerable<SessionViewModel>> GetAllSessionsAsync(CancellationToken ct = default)
        {
            var sessions = await _sessionRepository.GetAllSessionsWithTrainerAsync(ct: ct);
            return _mapper.Map<IEnumerable<SessionViewModel>>(sessions);
        }

        public async Task<SessionViewModel?> GetSessionDetailsAsync(int id, CancellationToken ct = default)
        {
            var session = await _sessionRepository.GetSessionWithTrainerAsync(id, ct);
            if (session is null) return null;

            return _mapper.Map<SessionViewModel>(session);
        }

        public async Task<IEnumerable<TrainerSelectListViewModel>> GetTrainersForDropDownAsync(CancellationToken ct = default)
        {
            var trainers = await _trainerRepository.GetAllAsync(ct);
            return _mapper.Map<IEnumerable<TrainerSelectListViewModel>>(trainers);
        }

        public async Task<bool> CreateSessionAsync(CreateSessionViewModel createSession, CancellationToken ct = default)
        {
            // Rules checked again here (never trust the form only)
            if (!IsValidTimeRange(createSession.StartDate, createSession.EndDate)) return false;
            if (createSession.Capacity is null or < 1 or > 25) return false;

            // Trainer must exist
            if (!await _trainerRepository.AnyAsync(T => T.Id == createSession.TrainerId, ct)) return false;

            // Trainer can't run two sessions at the same time
            if (await _sessionRepository.HasOverlappingSessionAsync(createSession.TrainerId, createSession.StartDate!.Value, createSession.EndDate!.Value, ct: ct))
                return false;

            var session = _mapper.Map<Session>(createSession);
            // CreatedAt is filled by the DB default GetDate()

            return await _sessionRepository.AddAsync(session, ct) > 0;
        }

        public async Task<UpdateSessionViewModel?> GetSessionToUpdateAsync(int id, CancellationToken ct = default)
        {
            var session = await _sessionRepository.FirstOrDefaultAsync(S => S.Id == id, ct: ct);

            // Only upcoming sessions can be edited
            if (session is null || session.StartDate <= DateTime.Now) return null;

            return _mapper.Map<UpdateSessionViewModel>(session);
        }

        public async Task<bool> UpdateSessionAsync(int id, UpdateSessionViewModel updateSession, CancellationToken ct = default)
        {
            // tracking = true --> EF will notice the changes and SaveChanges will update them
            var session = await _sessionRepository.FirstOrDefaultAsync(S => S.Id == id, true, ct);
            if (session is null) return false;

            // Only upcoming sessions can be edited
            if (session.StartDate <= DateTime.Now) return false;

            if (!IsValidTimeRange(updateSession.StartDate, updateSession.EndDate)) return false;

            if (!await _trainerRepository.AnyAsync(T => T.Id == updateSession.TrainerId, ct)) return false;

            // exclude the session itself from the overlap check
            if (await _sessionRepository.HasOverlappingSessionAsync(updateSession.TrainerId, updateSession.StartDate!.Value, updateSession.EndDate!.Value, id, ct))
                return false;

            _mapper.Map(updateSession, session);

            return await _sessionRepository.UpdateAsync(session,ct) > 0;
        }

        public async Task<bool> DeleteSessionAsync(int id, CancellationToken ct = default)
        {
            var session = await _sessionRepository.FirstOrDefaultAsync(S => S.Id == id, true, ct);
            if (session is null) return false;

            // Ongoing sessions can't be deleted
            if (session.Status == "Ongoing") return false;

            return await _sessionRepository.DeleteAsync(session, ct) > 0;
        }

        // StartDate in the future + EndDate > StartDate
        private static bool IsValidTimeRange(DateTime? start, DateTime? end)
        {
            if (start is null || end is null) return false;
            if (start.Value <= DateTime.Now) return false;
            return end.Value > start.Value;
        }
    }
}
