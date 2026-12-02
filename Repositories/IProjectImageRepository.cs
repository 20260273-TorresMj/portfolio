using Portfolio.Models;
using Portfolio.Models.ViewModels;


namespace Portfolio.Repositories;


public interface IProjectImageRepository
{
    Task<List<ProjectImage>> GetByProjectAsync(int projectId);
    Task<ProjectImage?> GetByIdAsync(int id);
    Task CreateAsync(ImageFormVm vm);
    Task UpdateAsync(ImageFormVm vm);
    Task DeleteAsync(int id);
}