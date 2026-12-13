using GymManagmentSystem.Services.Interfaces;
using GymManagmentSystem.ViewModels.Analytics;
using MVC05.Repositories.Classes;
using MVC05.Repositories.Interfaces;
using MVC06.Repositories.Interfaces;

namespace GymManagmentSystem.Services.Classes
{
    public class AnalyticsService : IAnalyticsService
    {
        private readonly IMemberRepository _memberRepository;
        private readonly IPlanRepository _planRepository;
        private readonly IMemberShipRepository _memberShipRepository;
        private readonly ISessionRepository _sessionRepository;
        private readonly ITrainerRepository _trainerRepository;

        public AnalyticsService(IMemberRepository memberRepository,IPlanRepository planRepository,IMemberShipRepository memberShipRepository,ISessionRepository sessionRepository,ITrainerRepository trainerRepository)
        {
            _memberRepository = memberRepository;
            _planRepository = planRepository;
            _memberShipRepository = memberShipRepository;
            _sessionRepository = sessionRepository;
            _trainerRepository = trainerRepository;
        }
        public async Task<AnalyticsViewModel> GetAnalyticsDataAsync(CancellationToken ct = default)
        {
            return new AnalyticsViewModel()
            {
                TotalMembers = await _memberRepository.CountAsync(null, ct),
                ActiveMembers = await _memberRepository.CountAsync(m => m.plans.Any(s => s.StartDate > DateTime.Now && s.EndDate > DateTime.Now), ct),
                TotalTrainers = await _trainerRepository.CountAsync(null, ct),
                ActivePlans=await _planRepository.CountAsync(p=>p.IsActive==true,ct),
                UpcomingSessions=await _sessionRepository.CountAsync(s=>s.StartDate>DateTime.Now),
                OngoingSessions=await _sessionRepository.CountAsync(s=>s.StartDate<=DateTime.Now&&s.EndDate>DateTime.Now,ct),
                CompletedSessions=await _sessionRepository.CountAsync(s=>s.EndDate<=DateTime.Now,ct),


            };


        }
    }
}
