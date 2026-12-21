using FitnessCenter.Core.Services;
using Microsoft.AspNetCore.Mvc;

namespace FitnessCenter.Web.Controllers;

public sealed class HomeController : Controller
{
    private readonly IFitnessCenterService _service;

    public HomeController(IFitnessCenterService service)
    {
        _service = service;
    }

    public IActionResult Index()
    {
        ViewBag.MemberCount = _service.GetMembers().Count;
        ViewBag.ClassCount = _service.GetClasses().Count;
        ViewBag.BookingCount = _service.GetBookings().Count;
        return View();
    }
}
