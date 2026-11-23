namespace Portfolio.Models;

public class ProjectImage
{
    public int ImageId { get; set; }
    public int ProjectId { get; set; }
    public string ImageUrl { get; set; } = "";
    public string? Caption { get; set; }
    public int SortOrder { get; set; }
}