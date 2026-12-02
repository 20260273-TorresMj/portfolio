using Microsoft.AspNetCore.Mvc;
using Portfolio.Repositories;

namespace Portfolio.Controllers;

public class HomeController : Controller
{
    private readonly CourseRepository _courses;

    public HomeController(CourseRepository courses)
    {
        _courses = courses;
    }

    public async Task<IActionResult> Index()
    {
        var courses = await _courses.GetAllAsync();
        return View(courses);
    }

    public IActionResult Error() => View();

    [Route("Home/Status")]
    public IActionResult Status(int code = 404)
    {
        ViewBag.Code = code;
        return View();
    }
}