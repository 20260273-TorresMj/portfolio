using System.ComponentModel.DataAnnotations;

namespace MyMvcApp.Models
{
    public class ViewerModel
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Name is required.")]
        [StringLength(100)]
        [Display(Name = "Viewer Name")]
        public string Name { get; set; } = string.Empty;

        [EmailAddress(ErrorMessage = "Invalid email address.")]
        [Display(Name = "Email")]
        public string? Email { get; set; }

        [Display(Name = "Active")]
        public bool IsActive { get; set; } = true;
    }
}