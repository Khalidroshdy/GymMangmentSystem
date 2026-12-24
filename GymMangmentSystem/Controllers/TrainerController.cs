using GymMangmentSystem.Services;
using GymMangmentSystem.ViewModels;
using Microsoft.AspNetCore.Mvc;

namespace GymMangmentSystem.Controllers;

public class TrainerController : Controller
{
    private readonly ITrainerService _service;

    public TrainerController(ITrainerService service) => _service = service;

    public async Task<IActionResult> Index() => View(await _service.GetAllAsync());

    public async Task<IActionResult> Details(int id)
    {
        var trainer = await _service.GetDetailsAsync(id);
        return trainer is null ? NotFound() : View(trainer);
    }

    public IActionResult Create() => View(new CreateTrainerViewModel());

    [HttpPost]
    public async Task<IActionResult> Create(CreateTrainerViewModel model)
    {
        if (!ModelState.IsValid) return View(model);

        var error = await _service.CreateAsync(model);
        if (error is not null)
        {
            ModelState.AddModelError("", error);
            return View(model);
        }
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Edit(int id)
    {
        var model = await _service.GetForEditAsync(id);
        return model is null ? NotFound() : View(model);
    }

    [HttpPost]
    public async Task<IActionResult> Edit(int id, EditTrainerViewModel model)
    {
        if (!ModelState.IsValid) return View(model);

        var error = await _service.UpdateAsync(id, model);
        if (error is not null)
        {
            ModelState.AddModelError("", error);
            return View(model);
        }
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Delete(int id)
    {
        var trainer = await _service.GetDetailsAsync(id);
        return trainer is null ? NotFound() : View(trainer);
    }

    [HttpPost, ActionName("Delete")]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var error = await _service.DeleteAsync(id);
        if (error is not null)
        {
            TempData["Error"] = error;
            return RedirectToAction(nameof(Delete), new { id });
        }
        return RedirectToAction(nameof(Index));
    }
}