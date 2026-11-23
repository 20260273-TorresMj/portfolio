using System.ComponentModel.DataAnnotations;

namespace Portfolio.Models.ViewModels;

public class ProjectFormVm
{
    public int ProjectId { get; set; }

    [Required]
    public int CourseId { get; set; }

    [Required, StringLength(150, MinimumLength = 3)]
    public string Title { get; set; } = "";

    [StringLength(2000)]
    public string? Description { get; set; }

    // Regex #2 — YouTube video link (optional)
    [RegularExpression(
        @"^$|^https?://(www\.)?(youtube\.com/watch\?v=|youtu\.be/|youtube\.com/shorts/)[A-Za-z0-9_\-]{11}",
        ErrorMessage = "Video must be a YouTube link (watch, youtu.be, or shorts).")]
    [StringLength(300)]
    public string? VideoUrl { get; set; }

    // Images: one URL per line. Regex #1 checked line-by-line in the server.
    public string ImageUrls { get; set; } = "";
}