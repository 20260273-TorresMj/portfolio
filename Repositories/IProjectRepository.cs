using Portfolio.Models;
using Portfolio.Models.ViewModels;


namespace Portfolio.Repositories;


public interface IProjectRepository
{
    Task<List<Project>> GetByCourseAsync(int courseId);
    Task<List<Project>> GetAllAsync();
    Task<Project?> GetByIdAsync(int id);
    Task<int> CreateWithImagesAsync(ProjectFormVm vm);
    Task UpdateWithImagesAsync(ProjectFormVm vm);
    Task DeleteAsync(int id);
}