using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using MVC06.Services.Interfaces;
using MVC06.ViewModels.Sessions;

namespace MVC06.Controllers
{
    [Authorize]
    public class SessionsController : Controller
    {
        // Named "Sessions" because the sidebar in _Layout links to asp-controller="Sessions"
       
            private readonly ISessionService _sessionService;

            public SessionsController(ISessionService sessionService)
            {
                _sessionService = sessionService;
            }

            // baseurl/Sessions/Index
            public async Task<IActionResult> Index(CancellationToken ct = default)
            {
                var sessions = await _sessionService.GetAllSessionsAsync(ct);
                return View(sessions);
            }

            // baseurl/Sessions/Details/5
            public async Task<IActionResult> Details(int id, CancellationToken ct = default)
            {
                var session = await _sessionService.GetSessionDetailsAsync(id, ct);
                if (session is null)
                {
                    TempData["ErrorMessage"] = "Session not found";
                    return RedirectToAction(nameof(Index));
                }
                return View(session);
            }

            [HttpGet]
            public async Task<IActionResult> Create(CancellationToken ct = default)
            {
                await LoadTrainersAsync(ct);
                return View();
            }

            [HttpPost]
            [ValidateAntiForgeryToken]
            public async Task<IActionResult> Create(CreateSessionViewModel createSession, CancellationToken ct = default)
            {
                if (!ModelState.IsValid) //Server Side Validation
                {
                    await LoadTrainersAsync(ct);
                    return View(createSession);
                }

                var result = await _sessionService.CreateSessionAsync(createSession, ct);
                if (!result)
                {
                    ModelState.AddModelError(string.Empty, "Can't create this session. The trainer may not exist or already has a session at this time");
                    await LoadTrainersAsync(ct);
                    return View(createSession);
                }

                TempData["SuccessMessage"] = "Session created successfully";
                return RedirectToAction(nameof(Index));
            }

            [HttpGet]
            public async Task<IActionResult> Edit(int id, CancellationToken ct = default)
            {
                var session = await _sessionService.GetSessionToUpdateAsync(id, ct);
                if (session is null)
                {
                    TempData["ErrorMessage"] = "Session not found or it has already started. Only upcoming sessions can be edited";
                    return RedirectToAction(nameof(Index));
                }
                await LoadTrainersAsync(ct);
                return View(session);
            }

            [HttpPost]
            [ValidateAntiForgeryToken]
            public async Task<IActionResult> Edit([FromRoute] int id, UpdateSessionViewModel updateSession, CancellationToken ct = default)
            {
                if (!ModelState.IsValid)
                {
                    await LoadTrainersAsync(ct);
                    return View(updateSession);
                }

                var result = await _sessionService.UpdateSessionAsync(id, updateSession, ct);
                if (!result)
                {
                    ModelState.AddModelError(string.Empty, "Failed to update. The session may have started, or the trainer already has a session at this time");
                    await LoadTrainersAsync(ct);
                    return View(updateSession);
                }

                TempData["SuccessMessage"] = "Session updated successfully";
                return RedirectToAction(nameof(Details), new { id });
            }

            [HttpGet]
            public async Task<IActionResult> Delete(int id, CancellationToken ct = default)
            {
                var session = await _sessionService.GetSessionDetailsAsync(id, ct);
                if (session is null)
                {
                    TempData["ErrorMessage"] = "Session not found";
                    return RedirectToAction(nameof(Index));
                }
                if (session.Status == "Ongoing")
                {
                    TempData["ErrorMessage"] = "Ongoing sessions can't be deleted";
                    return RedirectToAction(nameof(Details), new { id });
                }
                return View(session);
            }

            [HttpPost]
            [ValidateAntiForgeryToken]
            public async Task<IActionResult> DeleteConfirmed(int id, CancellationToken ct = default)
            {
                var result = await _sessionService.DeleteSessionAsync(id, ct);
                if (result)
                    TempData["SuccessMessage"] = "Session deleted successfully";
                else
                    TempData["ErrorMessage"] = "Can't delete this session. Ongoing sessions can't be deleted";

                return RedirectToAction(nameof(Index));
            }

            // Trainer dropdown (SelectList) for Create / Edit
            private async Task LoadTrainersAsync(CancellationToken ct)
            {
                ViewBag.Trainers = new SelectList(await _sessionService.GetTrainersForDropDownAsync(ct), "Id", "Name");
            }
        }
}
