using BasicDBManager.Models;

namespace BasicDBManager.Repositories
{
    public interface IProductRepository
    {
        // Query operations (async)
        Task<IEnumerable<Product>> GetAllAsync();
        Task<Product?> GetByIdAsync(int id);
        Task<bool> ExistsAsync(int id);

        // Modification operations (sync)
        void Add(Product product);
        void Update(Product product);
        void Delete(Product product);
        Task<Product?> GetByIdForUpdateAsync(int id);
    }
}
