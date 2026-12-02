using System.ComponentModel.DataAnnotations;

namespace Portfolio.Models.ViewModels;

public class ProjectFormVm
{
    public int ProjectId { get; set; }

    [Required(ErrorMessage = "Course ID is required")]
    public int CourseId { get; set; }

    [Required(ErrorMessage = "Title is required")]
    [StringLength(150, MinimumLength = 3, ErrorMessage = "Title must be between 3 and 150 characters")]
    public string Title { get; set; } = "";

    [StringLength(2000)]
    public string? Description { get; set; }

    [RegularExpression(@"^$|^https?://(www\.)?(youtube\.com/watch\?v=|youtu\.be/|youtube\.com/shorts/)[A-Za-z0-9_\-]{11}(.*)?$",
        ErrorMessage = "Must be a valid YouTube link.")]
    [StringLength(300)]
    public string? VideoUrl { get; set; }

    // Image URLs are separated by new lines
    public string ImageUrls { get; set; } = "";
}