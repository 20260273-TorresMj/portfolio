using Portfolio.Models;
using Portfolio.Models.ViewModels;

namespace Portfolio.Repositories;

public interface ICourseRepository
{
    Task<List<CourseModel>> GetAllAsync();
    Task<CourseModel?> GetByIdAsync(int id);
    Task<int> CreateAsync(CourseFormVm vm);
    Task UpdateAsync(CourseFormVm vm);
    Task DeleteAsync(int id);
}