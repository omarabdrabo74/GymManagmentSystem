using AutoMapper;
using MVC05.Enteties;
using MVC05.Repositories.Interfaces;
using MVC05.Services.Interfaces;
using MVC05.ViewModels.MemberShips;
using MVC06.ViewModels.MemberShips;

namespace MVC05.Services.Classes
{
    public class MemberShipService : IMemberShipService
    {
        private readonly IMemberShipRepository _memberShipRepository;
        private readonly IMapper _mapper;
        private readonly IMemberRepository _memberRepository;
        private readonly IPlanRepository _planRepository;

        public MemberShipService(IMemberShipRepository memberShipRepository,IMapper mapper,IMemberRepository memberRepository,IPlanRepository planRepository)
        {
            _memberShipRepository = memberShipRepository;
            _mapper = mapper;
            _memberRepository = memberRepository;
            _planRepository = planRepository;
        }

        public async Task<bool> CancelMemberShipAsync(int membershipid, CancellationToken ct = default)
        {
          
            var membership = await _memberShipRepository.FirstOrDefaultAsync(
               m => m.Id == membershipid && m.EndDate > DateTime.Now,
               tracking: true,
               ct: ct
           );

            if (membership == null) return false;
            if(membership.StartDate>DateTime.Now)//upcoming
            {
                //delete
                return await _memberShipRepository.DeleteAsync(membership, ct) > 0;
            }
            else
            {
              
                membership.EndDate = DateTime.Now;
                membership.UpdateAt= DateTime.Now;
                return await _memberShipRepository.UpdateAsync(membership, ct) > 0;
                //active 
                //update
            }
        }

        public async Task<bool> CreateMemberShipAsync(CreateMemberShipViewModel createMemberShip, CancellationToken ct = default)
        {
            if(!await _memberRepository.AnyAsync(m=>m.Id==createMemberShip.MemberId))return false;
            var plan=await _planRepository.GetByIdAsync(createMemberShip.PlanId,ct);
            if(plan==null||!plan.IsActive) return false;
            var startdate = createMemberShip.StartDate ?? DateTime.Now;
            if(startdate.Date<DateTime.Now.Date)return false;
           var latestdate=await _memberShipRepository.GetLatestEndDateAsync(createMemberShip.MemberId, DateTime.Now, ct);
            if (latestdate.HasValue && startdate < latestdate.Value)
            {
                startdate= latestdate.Value;
            }
            var membership = new MemberShip()
            {
                memberId = createMemberShip.MemberId,
                planId = createMemberShip.PlanId,
                StartDate = startdate,
                EndDate = startdate.AddDays(plan.DurationDays)
            };
            return await _memberShipRepository.AddAsync(membership,ct) > 0;
        }

        public async Task<IEnumerable<MemberShipsViewModel>> GetAllMemberShipsAsync(CancellationToken ct = default)
        {
            var memberShips = await _memberShipRepository.GetAllMemberShipsWithMemberAndPlanAsync(ct: ct);
            //mapping
         var memberShipsViewModels=  _mapper.Map<IEnumerable<MemberShipsViewModel>>(memberShips);
            return memberShipsViewModels;
   
        }

        public async Task<IEnumerable<MemberSelectListViewModel>> GetMembersForDropDownAsync(CancellationToken ct = default)
        {
           
            var members=await _memberRepository.GetAllAsync(ct: ct);
            return _mapper.Map<IEnumerable<MemberSelectListViewModel>>(members);
            
        }


        public async Task<IEnumerable<PlanSelectListViewModel>> GetPlansForDropDownAsync(CancellationToken ct = default)
        {
          var plans=await  _planRepository.GetAllAsync(p=>p.IsActive==true,ct);
            return _mapper.Map<IEnumerable<PlanSelectListViewModel>>(plans);       
        }
    }
}
