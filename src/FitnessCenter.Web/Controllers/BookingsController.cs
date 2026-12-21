using FitnessCenter.Core.Services;
using FitnessCenter.Web.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace FitnessCenter.Web.Controllers;

public sealed class BookingsController : Controller
{
    private readonly IFitnessCenterService _service;

    public BookingsController(IFitnessCenterService service)
    {
        _service = service;
    }

    public IActionResult Index() => View(_service.GetBookings());

    public IActionResult Create()
    {
        PopulateDropdowns();
        return View(new BookClassViewModel());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Create(BookClassViewModel model)
    {
        if (!ModelState.IsValid)
        {
            PopulateDropdowns();
            return View(model);
        }

        try
        {
            _service.BookClass(model.MemberId, model.ClassId);
            return RedirectToAction(nameof(Index));
        }
        catch (Exception ex)
        {
            ModelState.AddModelError(string.Empty, ex.Message);
            PopulateDropdowns();
            return View(model);
        }
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Cancel(Guid id)
    {
        _service.CancelBooking(id);
        return RedirectToAction(nameof(Index));
    }

    private void PopulateDropdowns()
    {
        ViewBag.Members = _service.GetMembers()
            .Select(m => new SelectListItem($"{m.Code} - {m.FullName} ({m.Plan.Name})", m.Id.ToString()))
            .ToList();

        ViewBag.Classes = _service.GetClasses()
            .Where(c => !c.IsCancelled)
            .Select(c => new SelectListItem($"{c.Title} ({c.StartTime:g} - {c.TrainerName})", c.Id.ToString()))
            .ToList();
    }
}
