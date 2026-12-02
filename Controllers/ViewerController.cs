using Microsoft.AspNetCore.Mvc;
using Portfolio.Repositories;

namespace Portfolio.Controllers;

public class ViewerController : Controller
{
    private readonly CourseRepository _courses;
    private readonly ProjectRepository _projects;
    private readonly ProjectImageRepository _images;

    public ViewerController(CourseRepository c, ProjectRepository p, ProjectImageRepository i)
    {
        _courses = c;
        _projects = p;
        _images = i;
    }

    // 1. Shows the list of 3 courses
    public async Task<IActionResult> Index()
    {
        var courses = await _courses.GetAllAsync();
        return View(courses);
    }

    // 2. This is what runs when you click "View projects"
    public async Task<IActionResult> Course(int id)
    {
        // Find the course in Supabase
        var course = await _courses.GetByIdAsync(id);
        if (course is null) return NotFound();

        // Find the projects attached to this course
        course.Projects = await _projects.GetByCourseAsync(id);

        // For each project, find its images
        foreach (var p in course.Projects)
            p.Images = await _images.GetByProjectAsync(p.ProjectId);

        return View(course);
    }

    // 3. Shows a specific project with its video and images
    public async Task<IActionResult> Project(int id)
    {
        var p = await _projects.GetByIdAsync(id);
        if (p is null) return NotFound();

        p.Images = await _images.GetByProjectAsync(id);
        return View(p);
    }
}