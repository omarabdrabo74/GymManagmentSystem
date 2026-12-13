using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using MVC05.Services.Interfaces;
using MVC05.ViewModels.Members;
using MVC06.Services.Interfaces;
using System.Reflection.Metadata.Ecma335;

namespace MVC05.Controllers
{
    [Authorize]
    public class MemberController : Controller
    {
        private readonly IMemberService _memberService;
        private readonly IAttachmentService _attachmentService;

        public MemberController(IMemberService memberService,IAttachmentService attachmentService)
        {
            _memberService = memberService;
            _attachmentService = attachmentService;
        }
        //list all members
        //baseurl/member/index
        public async Task< IActionResult> Index(CancellationToken ct = default)
        {
          var result=await  _memberService.GetAllMembersAsync();
            return View(result);
        }
        public async Task<IActionResult>Details(int id , CancellationToken ct = default)
        {
            
            var result=await _memberService.GetMembersDetailsAsync(id,ct);
            if (result == null)
            {
                TempData["ErrorMessage"] = "Member not found";
                return RedirectToAction("Index");
            }
            return View(result);
        }
        [HttpGet]
        public async Task<IActionResult> Create()
        {
            return View("Create");
        }
        [HttpPost]
        public async Task<IActionResult> Create(CreateMemberViewModel createMember,CancellationToken ct=default)
        {
            if (!ModelState.IsValid) return View(createMember);

         var result=await _memberService.CreateMemberAsync(createMember, ct);
            if (!result)
            {
                ModelState.AddModelError(string.Empty, "email or phone already exist");
                return View(createMember);
            }
            else
            {
                TempData["SuccessMessage"] = "Memeber Created Suuessfully";
                return RedirectToAction("Index");
            }
           
        }
        //Edit
        #region Edit
        [HttpGet]
        public async Task<IActionResult> Edit(int id, CancellationToken ct = default)
        {
            var member = await _memberService.GetMemebrToUpdateAsync(id, ct);
            if (member == null)
            {
                TempData["ErrorMessage"] = "Member not Found";
                return RedirectToAction("Index");
            }
            return View(member);
        }
        [HttpPost]
        public async Task<IActionResult> Edit([FromRoute] int id, UpdateMemberViewModel updateMember, CancellationToken ct = default)
        {
            if (!ModelState.IsValid) { return View(updateMember); } //server side 
            var result = await _memberService.UpdateMemberAsync(id, updateMember, ct);
            if (!result)
            {
                ModelState.AddModelError(string.Empty, "failed to update");
                return View(updateMember);
            }
            else
            {
                TempData["SuccessMessage"] = "member updated succeffully";
                return RedirectToAction("Details", new { Id = id });
            }
        }
        #endregion
        //Delete 
        [HttpGet]
        public async Task<IActionResult> Delete(int id, CancellationToken ct = default)
        {
            var memberviewmodel= await _memberService.GetMembersDetailsAsync(id, ct);
            if(memberviewmodel is null)
            {
                TempData["ErrorMessage"] = "Cannot found member";
                return RedirectToAction("Index");
            }
            return View(memberviewmodel);
        }
        [HttpPost]
        [ActionName("Delete")]
        public async Task<IActionResult>DeleteConfirmed(int id ,CancellationToken ct = default)
        {
          var result=await  _memberService.DeleteMemberAsync(id,ct);
            if (result)
            {
                TempData["SuccessMessage"] = "Member deleted successfully";
           
            }
            else
            {
                TempData["ErrorMessage"] = "Cannot delete Member";
               
            }
            return RedirectToAction("Index");
        }
        [HttpGet]
        public async Task<IActionResult>Picture(int id,CancellationToken ct = default)
        {
         var photo=await   _memberService.GetMemberPhotoAsync(id, ct);
            if (string.IsNullOrEmpty(photo)) return NotFound();
        
            var file =  _attachmentService.GetFile(photo, "MembersPictures");
            if(file is null) return NotFound();
            return File(file.Value.stream, file.Value.ContentType);

        }
       
    }
}
