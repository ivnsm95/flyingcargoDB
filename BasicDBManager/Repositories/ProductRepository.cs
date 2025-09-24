using BasicDBManager.Models;
using Microsoft.EntityFrameworkCore;

namespace BasicDBManager.Repositories
{
    public class ProductRepository : IProductRepository
    {
        private readonly ApplicationDbContext _context;

        public ProductRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Product>> GetAllAsync()
        {
            try
            {
                Console.WriteLine("ProductRepository.GetAllAsync - Starting query");
                var products = await _context.Products
                    .Include(p => p.Categories)
                    .OrderBy(p => p.ProductId)
                    .ToListAsync();
                Console.WriteLine($"ProductRepository.GetAllAsync - Found {products.Count} products");
                return products;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error in ProductRepository.GetAllAsync: {ex.Message}");
                Console.WriteLine($"Stack trace: {ex.StackTrace}");
                throw;
            }
        }

        public async Task<Product?> GetByIdAsync(int id)
        {
            return await _context.Products
                .Include(p => p.Categories)
                .FirstOrDefaultAsync(p => p.ProductId == id);
        }

        public void Add(Product product)
        {
            product.CreatedAt = DateTime.UtcNow;
            _context.Products.Add(product);
        }

        public void Update(Product product)
        {
            _context.Products.Update(product);
        }

        public void Delete(Product product)
        {
            _context.Products.Remove(product);
        }

        public async Task<Product?> GetByIdForUpdateAsync(int id)
        {
            return await _context.Products
                .Include(p => p.Categories)
                .FirstOrDefaultAsync(p => p.ProductId == id);
        }

        public async Task<bool> ExistsAsync(int id)
        {
            return await _context.Products.AnyAsync(p => p.ProductId == id);
        }
    }
}
