using MyMvcApp.Models;

namespace MyMvcApp.Data
{
    public static class ViewerRepository
    {
        private static readonly List<ViewerModel> _viewers = new()
        {
            new ViewerModel { Id = 1, Name = "Alice",   Email = "alice@example.com",  IsActive = true  },
            new ViewerModel { Id = 2, Name = "Bob",     Email = "bob@example.com",    IsActive = false },
            new ViewerModel { Id = 3, Name = "Charlie", Email = "charlie@example.com", IsActive = true  }
        };

        public static List<ViewerModel> GetAll() => _viewers;

        public static ViewerModel? GetById(int id) =>
            _viewers.FirstOrDefault(v => v.Id == id);

        public static void Update(ViewerModel model)
        {
            var existing = GetById(model.Id);
            if (existing != null)
            {
                existing.Name = model.Name;
                existing.Email = model.Email;
                existing.IsActive = model.IsActive;
            }
        }
    }
}