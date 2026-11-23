namespace Portfolio.Models;

public class CourseModel
{
    public int CourseId { get; set; }
    public string Code { get; set; } = "";
    public string Title { get; set; } = "";
    public string? Description { get; set; }
    public string Semester { get; set; } = "";
    public int YearTaken { get; set; }
    public List<Project> Projects { get; set; } = new();
}