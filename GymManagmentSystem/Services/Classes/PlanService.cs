using MVC05.Enteties;
using MVC05.Repositories.Classes;
using MVC05.Repositories.Interfaces;
using MVC05.Services.Interfaces;
using MVC05.ViewModels.Plans;

namespace MVC05.Services.Classes
{
    public class PlanService : IPlanService
    {
        private readonly IGenericRepository<Plan> _planRepository;
        private readonly IMemberShipRepository _memberShipRepository;

        public PlanService(IGenericRepository<Plan> planRepository,IMemberShipRepository memberShipRepository)
        {
            _planRepository = planRepository;
            _memberShipRepository = memberShipRepository;
        }

  

        public async Task<IEnumerable<PlanViewModel>> GetAllPlansAsync(CancellationToken ct = default)
        {
            //Get plans from db
            //mapping
            var plans = await  _planRepository.GetAllAsync(ct);
       
            var planviewmodels = plans.Select(p => new PlanViewModel()
            {
                Id = p.Id,
                Name = p.Name,
                Description = p.Description,
                DurationDays = p.DurationDays,
                Price = p.Price,
                IsActive = p.IsActive,
            });
            return planviewmodels;
        }

        public async Task<EditPlanViewModel?> GetPlanToUpdateAsync(int id, CancellationToken ct = default)
        {
            var plan = await _planRepository.GetByIdAsync(id, ct);
            if (plan is null || !plan.IsActive) return null;
            
            var flag = await _memberShipRepository.AnyAsync(m => m.planId == id && m.EndDate > DateTime.Now, ct);
            if (flag) return null;
           

            //plan--->EditPlanViewModel--->casting
            //mapping
            var planviewmodel = new EditPlanViewModel()
            {
                PlanName = plan.Name,
                Description = plan.Description,
                DurationDays = plan.DurationDays,
                Price = plan.Price,
            };
            return planviewmodel;
        }

        public async Task<bool> ToggleActivationAsync(int id, CancellationToken ct = default)
        {
            var plan = await _planRepository.GetByIdAsync(id, ct);
            if (plan is null ) return false;

            var flag = await _memberShipRepository.AnyAsync(m => m.planId == id && m.EndDate > DateTime.Now, ct);
            if (flag) return false;

            plan.IsActive = !plan.IsActive;
            plan.UpdateAt = DateTime.Now;
            return await _planRepository.UpdateAsync(plan,ct) > 0;
        }

        public async Task<bool> UpdatePlanAsync(int id,EditPlanViewModel viewmodel, CancellationToken ct = default)
        {
            var plan = await _planRepository.GetByIdAsync(id, ct);
            if (plan is null || !plan.IsActive) return false;

            var flag = await _memberShipRepository.AnyAsync(m => m.planId == id && m.EndDate > DateTime.Now, ct);
            if (flag) return false;

            //apply Update
            plan.Price = viewmodel.Price;
            plan.Description = viewmodel.Description;
            plan.DurationDays = viewmodel.DurationDays;
            plan.UpdateAt = DateTime.Now;
            //save changes
            var result = await _planRepository.UpdateAsync(plan,ct);
            if (result > 0)
            {
                //success massege
                return true;
            }
            else
            {
           return false;
            }
        }
    }
}
