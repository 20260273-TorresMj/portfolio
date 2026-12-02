using System.ComponentModel.DataAnnotations;

namespace Portfolio.Models.ViewModels;

public class ImageFormVm
{
    public int ImageId { get; set; }

    [Required]
    public int ProjectId { get; set; }

    [Required]
    // LOOSENED REGEX: Just checks for http/https instead of requiring .jpg
    [RegularExpression(@"^https?://.+", ErrorMessage = "Must be a valid http/https URL.")]
    [StringLength(500)]
    public string ImageUrl { get; set; } = "";

    [StringLength(200)]
    public string? Caption { get; set; }

    [Range(0, 9999)]
    public int SortOrder { get; set; }
}