using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MVC05.Contexts;
using MVC05.Enteties;
using MVC05.Repositories.Classes;
using MVC05.Repositories.Interfaces;
using MVC05.Services.Interfaces;
using MVC05.ViewModels.Plans;
namespace MVC05.Controllers
{
    [Authorize]
    public class PlansController : Controller
    {
      

        private readonly IPlanService _planService;

        public PlansController(IPlanService planService)
        {
            _planService = planService;
        }
        #region GetAllPlans
        [AllowAnonymous]
        [HttpGet]
        public async Task<IActionResult> Index(CancellationToken ct = default)
        {

           var planViewModels=await _planService.GetAllPlansAsync(ct);
            return View(planViewModels);
        }
        #endregion


        #region Edit Actions
        [Authorize(Roles ="SuperAdmin")]
        [HttpGet]
        public async Task<IActionResult> Edit(int id, CancellationToken ct = default)
        {

          var planviewmodel=await _planService.GetPlanToUpdateAsync(id,ct);
            if(planviewmodel is null)
            {
                TempData["ErrorMessage"] = "This Plan cannot be updated";
                return RedirectToAction("Index");
            }
            return View(planviewmodel);
        }
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "SuperAdmin")]
        [HttpPost]

        public async Task<IActionResult> Edit([FromRoute]int id, EditPlanViewModel plan, CancellationToken ct = default)
        {
            //check here data
            if (!ModelState.IsValid) { return View(plan); }//server side validation
            var result =await _planService.UpdatePlanAsync(id, plan, ct);
            if (result)
            {
                TempData["SuccessMassege"] = "Plan Updated Successfully";
                return RedirectToAction("Index");
            }
            else
            {
                ModelState.AddModelError(string.Empty, "Failed to Update Plan");
                return View(plan);
            }

        
        }
        #endregion
        [Authorize(Roles = "SuperAdmin")]
        [HttpPost]
        public async Task< IActionResult> ToggleStatus(int id, CancellationToken ct = default)
        {
            var result=await  _planService.ToggleActivationAsync(id,ct);
            if (result)
            {
                TempData["SuccessMassege"] = "Plan status changed";
            }
            else
            {
                TempData["ErrorMassege"] = "failed to change plan status";
            }
            return RedirectToAction("Index");
        }
    }
}
