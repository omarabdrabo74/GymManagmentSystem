using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MVC05.Services.Interfaces;
using MVC05.ViewModels.Trainers;

namespace MVC05.Controllers
{
    [Authorize(Roles ="SuperAdmin")]
    public class TrainersController : Controller
    {
        private readonly ITrainerService _trainerService;

        public TrainersController(ITrainerService trainerService)
        {
            _trainerService = trainerService;
        }
        // baseurl/Trainers/Index
        public async Task<IActionResult> Index(CancellationToken ct = default)
        {
            var trainers = await _trainerService.GetAllTrainersAsync(ct);
            return View(trainers);
        }
        // baseurl/Trainers/Details/5
        public async Task<IActionResult> Details(int id, CancellationToken ct = default)
        {
            var trainers = await _trainerService.GetTrainerDetailsAsync(id, ct);
            if (trainers == null)
            {
                TempData["ErrorMessage"] = "Trainer not found";
                return RedirectToAction(nameof(Index));

            }
            return View(trainers);
        }
        // ---------------- Create ----------------
        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(CreateTrainerViewModel createTrainer, CancellationToken ct = default)
        {
            if (!ModelState.IsValid) return View(createTrainer); // server side validation

            var result = await _trainerService.CreateTrainerAsync(createTrainer, ct);
            if (!result)
            {
                ModelState.AddModelError(string.Empty, "Email or phone already exists");
                return View(createTrainer);
            }

            TempData["SuccessMessage"] = "Trainer created successfully";
            return RedirectToAction(nameof(Index));
        }



        // ---------------- Edit ----------------
        [HttpGet]
        public async Task<IActionResult> Edit(int id, CancellationToken ct = default)
        {
            var trainer = await _trainerService.GetTrainerToUpdateAsync(id, ct);
            if (trainer is null)
            {
                TempData["ErrorMessage"] = "Trainer not found";
                return RedirectToAction(nameof(Index));
            }
            return View(trainer);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit([FromRoute] int id, UpdateTrainerViewModel updateTrainer, CancellationToken ct = default)
        {
            if (!ModelState.IsValid) return View(updateTrainer);

            var result = await _trainerService.UpdateTrainerAsync(id, updateTrainer, ct);
            if (!result)
            {
                ModelState.AddModelError(string.Empty, "Failed to update. Email or phone may already be used by another trainer");
                return View(updateTrainer);
            }

            TempData["SuccessMessage"] = "Trainer updated successfully";
            return RedirectToAction(nameof(Details), new { id });

        }

        // ---------------- Delete ----------------
        [HttpGet]
        public async Task<IActionResult> Delete(int id, CancellationToken ct = default)
        {
            var trainer = await _trainerService.GetTrainerDetailsAsync(id, ct);
            if (trainer is null)
            {
                TempData["ErrorMessage"] = "Trainer not found";
                return RedirectToAction(nameof(Index));
            }
            return View(trainer);
        }

        [HttpPost]
        [ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id, CancellationToken ct = default)
        {
            var result = await _trainerService.DeleteTrainerAsync(id, ct);
            if (result)
                TempData["SuccessMessage"] = "Trainer deleted successfully";
            else
                TempData["ErrorMessage"] = "Can't delete this trainer. Trainers with sessions on record can't be deleted";

            return RedirectToAction(nameof(Index));
        }
    }
}
