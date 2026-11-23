using System.ComponentModel.DataAnnotations;

namespace Portfolio.Models.ViewModels;

public class ImageFormVm
{
    public int ImageId { get; set; }

    [Required]
    public int ProjectId { get; set; }

    // Regex #3 — image URL (http/https, ends with image extension)
    [Required]
    [RegularExpression(
        @"^https?://.+\.(png|jpe?g|gif|webp|svg)(\?.*)?$",
        ErrorMessage = "Must be a public image URL ending in .png/.jpg/.jpeg/.gif/.webp/.svg")]
    [StringLength(500)]
    public string ImageUrl { get; set; } = "";

    [StringLength(200)]
    public string? Caption { get; set; }

    [Range(0, 9999)]
    public int SortOrder { get; set; }
}