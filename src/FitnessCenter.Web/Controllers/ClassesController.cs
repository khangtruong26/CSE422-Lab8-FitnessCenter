using FitnessCenter.Core.Services;
using FitnessCenter.Web.Models;
using Microsoft.AspNetCore.Mvc;

namespace FitnessCenter.Web.Controllers;

public sealed class ClassesController : Controller
{
    private readonly IFitnessCenterService _service;

    public ClassesController(IFitnessCenterService service)
    {
        _service = service;
    }

    public IActionResult Index(string? trainerName, DateTime? date)
    {
        ViewBag.TrainerName = trainerName;
        ViewBag.Date = date?.ToString("yyyy-MM-dd");
        return View(_service.GetClasses(trainerName, date));
    }

    public IActionResult Create() => View(new ClassFormViewModel());

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Create(ClassFormViewModel model)
    {
        if (!ModelState.IsValid) return View(model);

        try
        {
            _service.AddClass(model.Title, Guid.NewGuid(), model.TrainerName, model.StartTime, model.EndTime, model.Capacity);
            return RedirectToAction(nameof(Index));
        }
        catch (Exception ex)
        {
            ModelState.AddModelError(string.Empty, ex.Message);
            return View(model);
        }
    }

    public IActionResult Edit(Guid id)
    {
        var cls = _service.GetClassById(id);
        if (cls is null) return NotFound();

        return View(new ClassFormViewModel
        {
            Id = cls.Id,
            Title = cls.Title,
            TrainerName = cls.TrainerName,
            StartTime = cls.StartTime,
            EndTime = cls.EndTime,
            Capacity = cls.Capacity
        });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Edit(ClassFormViewModel model)
    {
        if (!ModelState.IsValid) return View(model);

        try
        {
            _service.UpdateClass(model.Id, model.Title, model.TrainerName, model.StartTime, model.EndTime, model.Capacity);
            return RedirectToAction(nameof(Index));
        }
        catch (Exception ex)
        {
            ModelState.AddModelError(string.Empty, ex.Message);
            return View(model);
        }
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Cancel(Guid id, string reason = "Schedule change")
    {
        _service.CancelClass(id, reason);
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Delete(Guid id)
    {
        _service.DeleteClass(id);
        return RedirectToAction(nameof(Index));
    }
}
