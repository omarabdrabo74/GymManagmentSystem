using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using MVC05.Services.Interfaces;
using MVC06.ViewModels.MemberShips;

namespace MVC05.Controllers
{
    [Authorize]
    public class MemberShipsController: Controller
    {
      
        private readonly IMemberShipService _memberShipService;

        public MemberShipsController(IMemberShipService memberShipService)
        {
            _memberShipService = memberShipService;
        }
        public async Task<IActionResult> Index(CancellationToken ct=default)
        {
           var memberShipsViews=await _memberShipService.GetAllMemberShipsAsync(ct);
            return View(memberShipsViews);
        }
        [HttpGet]
        public async Task<IActionResult> Create(int? memberid,CancellationToken ct = default) { 
            //list members
            ViewBag.members=new SelectList(await _memberShipService.GetMembersForDropDownAsync(ct),"Id","Name");
            //list plans
            ViewBag.plans = new SelectList(await _memberShipService.GetPlansForDropDownAsync(ct),"Id","Name");
            return View(new CreateMemberShipViewModel() { MemberId=memberid??0,StartDate=DateTime.Today});
        }
        [HttpPost]
        public async Task<IActionResult> Create(CreateMemberShipViewModel createMemberShipViewModel, CancellationToken ct = default) {
            if (ModelState.IsValid)
            {
                 var result=await _memberShipService.CreateMemberShipAsync(createMemberShipViewModel, ct);
                if (result)
                {
                    TempData["SuccessMessage"] = "MemberShip Created Successfully";
                    return RedirectToAction("Index");
                }
                ModelState.AddModelError(string.Empty, "Cannot Created MemberShip");
                //list members
                ViewBag.members = new SelectList(await _memberShipService.GetMembersForDropDownAsync(ct), "Id", "Name");
                //list plans
                ViewBag.plans = new SelectList(await _memberShipService.GetPlansForDropDownAsync(ct), "Id", "Name");
            }

            return View(createMemberShipViewModel);
        }
        [HttpPost]
        public async Task<IActionResult> Cancel(int id, CancellationToken ct = default)
        {
         var result=await   _memberShipService.CancelMemberShipAsync(id, ct);
            if (result==true)
            {
                TempData["SuccessMessage"] = "MemberShip Cancelled Succssufully";
            }
            else
            {
                TempData["ErrorMessage"] = "Cannot Cancel membership";
            }

            return RedirectToAction("Index");
        }
    }
}
