using Microsoft.AspNetCore.Mvc;
using Npgsql;
using Portfolio.Models.ViewModels;
using Portfolio.Repositories;

namespace Portfolio.Controllers;

public class EditorController : Controller
{
    private readonly ICourseRepository _courses;
    private readonly IProjectRepository _projects;
    private readonly IProjectImageRepository _images;

    public EditorController(ICourseRepository c, IProjectRepository p, IProjectImageRepository i)
    { _courses = c; _projects = p; _images = i; }

    public async Task<IActionResult> Index() =>
        View(await _courses.GetAllAsync());

    // ---------- COURSES ----------
    public async Task<IActionResult> Course(int? id)
    {
        if (id is null || id == 0) return View(new CourseFormVm());
        var c = await _courses.GetByIdAsync(id.Value);
        if (c is null) return NotFound();
        return View(new CourseFormVm
        {
            CourseId = c.CourseId,
            Code = c.Code,
            Title = c.Title,
            Description = c.Description,
            Semester = c.Semester,
            YearTaken = c.YearTaken
        });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Course(CourseFormVm vm)
    {
        if (!ModelState.IsValid) return View(vm);
        try
        {
            if (vm.CourseId == 0) await _courses.CreateAsync(vm);
            else await _courses.UpdateAsync(vm);
            return RedirectToAction(nameof(Index));
        }
        catch (PostgresException ex)
        {
            if (ex.SqlState == "23505")
                ModelState.AddModelError(nameof(vm.Code), $"Course code '{vm.Code}' already exists.");
            else if (ex.SqlState == "23514")
                ModelState.AddModelError("", "A CHECK constraint failed — please review your values.");
            else
                ModelState.AddModelError("", "Database error: " + ex.MessageText);
            return View(vm);
        }
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> CourseDelete(int id)
    {
        try
        {
            await _courses.DeleteAsync(id);
            TempData["Ok"] = "Course deleted.";
        }
        catch (PostgresException ex)
        {
            if (ex.SqlState == "23503")
                TempData["Err"] = "Cannot delete: other rows still reference this course (FK 23503).";
            else if (ex.SqlState == "23505")
                TempData["Err"] = "Unique violation (23505).";
            else if (ex.SqlState == "23514")
                TempData["Err"] = "Check violation (23514).";
            else
                TempData["Err"] = "Database error: " + ex.MessageText;
        }
        return RedirectToAction(nameof(Index));
    }

    // ---------- PROJECTS ----------
    public async Task<IActionResult> Project(int? id, int? courseId)
    {
        if (id is null || id == 0)
        {
            return View(new ProjectFormVm { CourseId = courseId ?? 0 });
        }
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
        if (!ModelState.IsValid) return View(vm);

        // Regex check line-by-line for image URLs (browser already checks pattern per box;
        // we re-check each line on the server).
        var lines = (vm.ImageUrls ?? "").Split('\n', StringSplitOptions.RemoveEmptyEntries)
                                       .Select(s => s.Trim()).ToList();
        for (int i = 0; i < lines.Count; i++)
        {
            if (!System.Text.RegularExpressions.Regex.IsMatch(
                    lines[i], @"^https?://.+\.(png|jpe?g|gif|webp|svg)(\?.*)?$"))
            {
                ModelState.AddModelError(nameof(vm.ImageUrls),
                    $"Line {i + 1} is not a valid image URL: {lines[i]}");
            }
        }
        if (!ModelState.IsValid) return View(vm);

        try
        {
            if (vm.ProjectId == 0) await _projects.CreateWithImagesAsync(vm);
            else await _projects.UpdateWithImagesAsync(vm);
            return RedirectToAction(nameof(Index));
        }
        catch (PostgresException ex)
        {
            // Rollback already happened. Show message.
            if (ex.SqlState == "23505")
                ModelState.AddModelError("", "Rollback: the same image URL appears twice — nothing was saved.");
            else if (ex.SqlState == "23503")
                ModelState.AddModelError("", "Invalid course (FK 23503). Nothing was saved.");
            else if (ex.SqlState == "23514")
                ModelState.AddModelError("", "A CHECK constraint failed (23514). Nothing was saved.");
            else
                ModelState.AddModelError("", "Database error: " + ex.MessageText);
            return View(vm);
        }
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> ProjectDelete(int id)
    {
        try
        {
            await _projects.DeleteAsync(id);
            TempData["Ok"] = "Project deleted.";
        }
        catch (PostgresException ex)
        {
            TempData["Err"] = ex.SqlState switch
            {
                "23503" => "Cannot delete: referenced elsewhere (23503).",
                "23505" => "Unique violation (23505).",
                "23514" => "Check violation (23514).",
                _ => "Database error: " + ex.MessageText
            };
        }
        return RedirectToAction(nameof(Index));
    }

    // ---------- IMAGES ----------
    public async Task<IActionResult> Image(int? id, int projectId)
    {
        if (id is null || id == 0)
            return View(new ImageFormVm { ProjectId = projectId });
        var img = await _images.GetByIdAsync(id.Value);
        if (img is null) return NotFound();
        return View(new ImageFormVm
        {
            ImageId = img.ImageId,
            ProjectId = img.ProjectId,
            ImageUrl = img.ImageUrl,
            Caption = img.Caption,
            SortOrder = img.SortOrder
        });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Image(ImageFormVm vm)
    {
        if (!ModelState.IsValid) return View(vm);
        try
        {
            if (vm.ImageId == 0) await _images.CreateAsync(vm);
            else await _images.UpdateAsync(vm);
            return RedirectToAction(nameof(Project), new { id = vm.ProjectId });
        }
        catch (PostgresException ex)
        {
            if (ex.SqlState == "23505")
                ModelState.AddModelError(nameof(vm.ImageUrl), "This image URL already exists for the project.");
            else if (ex.SqlState == "23503")
                ModelState.AddModelError("", "Invalid project reference (23503).");
            else if (ex.SqlState == "23514")
                ModelState.AddModelError(nameof(vm.ImageUrl), "Image URL failed the CHECK constraint (23514).");
            else
                ModelState.AddModelError("", "Database error: " + ex.MessageText);
            return View(vm);
        }
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> ImageDelete(int id, int projectId)
    {
        try { await _images.DeleteAsync(id); TempData["Ok"] = "Image deleted."; }
        catch (PostgresException ex)
        {
            TempData["Err"] = ex.SqlState switch
            {
                "23503" => "Cannot delete: referenced elsewhere (23503).",
                "23505" => "Unique violation (23505).",
                "23514" => "Check violation (23514).",
                _ => "Database error: " + ex.MessageText
            };
        }
        return RedirectToAction(nameof(Project), new { id = projectId });
    }
}