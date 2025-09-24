using BasicDBManager.Models;

namespace BasicDBManager.Repositories
{
    public interface ICategoryRepository
    {
        // Query operations (async)
        Task<IEnumerable<Category>> GetAllAsync();
        Task<Category?> GetByIdAsync(int id);
        Task<bool> ExistsAsync(int id);

        // Modification operations (sync)
        void Add(Category category);
        void Update(Category category);
        void Delete(Category category);
        Task<Category?> GetByIdForUpdateAsync(int id);
    }
}
