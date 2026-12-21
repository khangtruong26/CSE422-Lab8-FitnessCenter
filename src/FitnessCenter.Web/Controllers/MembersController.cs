using FitnessCenter.Core.Services;
using FitnessCenter.Web.Models;
using Microsoft.AspNetCore.Mvc;

namespace FitnessCenter.Web.Controllers;

public sealed class MembersController : Controller
{
    private readonly IFitnessCenterService _service;

    public MembersController(IFitnessCenterService service)
    {
        _service = service;
    }

    public IActionResult Index(string? search)
    {
        ViewBag.Search = search;
        return View(_service.GetMembers(search));
    }

    public IActionResult Create() => View(new CreateMemberViewModel());

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Create(CreateMemberViewModel model)
    {
        if (!ModelState.IsValid) return View(model);

        try
        {
            _service.AddMember(model.Code, model.FullName, model.Email, model.Phone, model.PlanType, model.Months);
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
        var member = _service.GetMemberById(id);
        if (member is null) return NotFound();

        return View(new EditMemberViewModel
        {
            Id = member.Id,
            FullName = member.FullName,
            Email = member.Email,
            Phone = member.Phone,
            PlanType = member.Plan.Type
        });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Edit(EditMemberViewModel model)
    {
        if (!ModelState.IsValid) return View(model);

        try
        {
            _service.UpdateMember(model.Id, model.FullName, model.Email, model.Phone, model.PlanType);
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
    public IActionResult Delete(Guid id)
    {
        _service.DeleteMember(id);
        return RedirectToAction(nameof(Index));
    }
}
