using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Npgsql;
using Portfolio.Models.ViewModels;
using Portfolio.Repositories;

namespace Portfolio.Controllers;

[Authorize]
public class EditorController : Controller
{
    private readonly CourseRepository _courses;
    private readonly ProjectRepository _projects;
    private readonly ProjectImageRepository _images;

    public EditorController(CourseRepository c, ProjectRepository p, ProjectImageRepository i)
    { _courses = c; _projects = p; _images = i; }

    public async Task<IActionResult> Index() => View(await _courses.GetAllAsync());

    // ... (Course methods) ...

    public async Task<IActionResult> Project(int? id, int? courseId)
    {
        if (id is null || id == 0) return View(new ProjectFormVm { CourseId = courseId ?? 0 });
        var p = await _projects.GetByIdAsync(id.Value);
        if (p is null) return NotFound();
        var imgs = await _images.GetByProjectAsync(p.ProjectId);
        return View(new ProjectFormVm
        {
            ProjectId = p.ProjectId,
            CourseId = p.CourseId,
            Title = p.Title,
            Description = p.Description,
            VideoUrl = p.VideoUrl,
            ImageUrls = string.Join("\n", imgs.Select(i => i.ImageUrl))
        });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Project(ProjectFormVm vm)
    {
        // 1. Remove custom image validation so the transaction can catch duplicates
        if (!ModelState.IsValid) return View(vm);

        try
        {
            if (vm.ProjectId == 0) await _projects.CreateWithImagesAsync(vm);
            else await _projects.UpdateWithImagesAsync(vm);
            return RedirectToAction(nameof(Index));
        }
        catch (PostgresException ex)
        {
            // 2. Catch the database errors (Duplicate URLs, FK, Check)
            if (ex.SqlState == "23505") ModelState.AddModelError("", "Rollback: the same image URL appears twice — nothing was saved.");
            else if (ex.SqlState == "23503") ModelState.AddModelError("", "Invalid course (FK 23503). Nothing was saved.");
            else if (ex.SqlState == "23514") ModelState.AddModelError("", "A CHECK constraint failed (23514). Nothing was saved.");
            else ModelState.AddModelError("", "Database error: " + ex.MessageText);
            return View(vm);
        }
    }

    // ... (rest of Editor code) ...
}