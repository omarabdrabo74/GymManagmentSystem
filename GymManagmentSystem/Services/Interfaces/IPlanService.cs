using MVC05.ViewModels.Plans;
using System.Collections;

namespace MVC05.Services.Interfaces
{
    public interface IPlanService
    {
        Task<IEnumerable<PlanViewModel>> GetAllPlansAsync(CancellationToken ct = default);
     Task<EditPlanViewModel?>   GetPlanToUpdateAsync(int id,CancellationToken ct = default);
        Task<bool> UpdatePlanAsync(int id,EditPlanViewModel viewmodel,CancellationToken ct=default);
        Task<bool>ToggleActivationAsync(int id,CancellationToken ct=default);

    }
}
