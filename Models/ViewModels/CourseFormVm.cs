using System.ComponentModel.DataAnnotations;

namespace Portfolio.Models.ViewModels;

public class CourseFormVm
{
    public int CourseId { get; set; }

    [Required, StringLength(20, MinimumLength = 3)]
    [RegularExpression(@"^[A-Z0-9]+$", ErrorMessage = "Code must be UPPERCASE letters/digits only.")]
    public string Code { get; set; } = "";

    [Required, StringLength(150, MinimumLength = 3)]
    public string Title { get; set; } = "";

    [StringLength(2000)]
    public string? Description { get; set; }

    [Required, StringLength(30)]
    public string Semester { get; set; } = "1st Semester";

    [Range(2000, 2100)]
    public int YearTaken { get; set; } = DateTime.UtcNow.Year;
}