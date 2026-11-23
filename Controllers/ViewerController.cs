using Microsoft.AspNetCore.Mvc;
using Portfolio.Repositories;

namespace Portfolio.Controllers;

public class ViewerController : Controller
{
    private readonly ICourseRepository _courses;
    private readonly IProjectRepository _projects;
    private readonly IProjectImageRepository _images;

    public ViewerController(ICourseRepository c, IProjectRepository p, IProjectImageRepository i)
    {
        _courses = c;
        _projects = p;
        _images = i;
    }

    public async Task<IActionResult> Index() => View(await _courses.GetAllAsync());

    public async Task<IActionResult> Course(int id)
    {
        var course = await _courses.GetByIdAsync(id);
        if (course is null) return NotFound();

        course.Projects = await _projects.GetByCourseAsync(id);
        foreach (var p in course.Projects)
            p.Images = await _images.GetByProjectAsync(p.ProjectId);

        return View(course);
    }

    public async Task<IActionResult> Project(int id)
    {
        var p = await _projects.GetByIdAsync(id);
        if (p is null) return NotFound();
        p.Images = await _images.GetByProjectAsync(id);
        return View(p);
    }
}