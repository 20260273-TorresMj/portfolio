using Microsoft.AspNetCore.Mvc;
using Portfolio.Repositories;

namespace Portfolio.Controllers;

public class HomeController : Controller
{
    private readonly ICourseRepository _courses;
    public HomeController(ICourseRepository courses) => _courses = courses;

    public async Task<IActionResult> Index() => View(await _courses.GetAllAsync());

    public IActionResult Error() => View();

    [Route("Home/Status")]
    public IActionResult Status(int code = 404)
    {
        ViewBag.Code = code;
        return View();
    }
}