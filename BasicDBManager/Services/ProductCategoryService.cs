using BasicDBManager.DTOs;
using BasicDBManager.Models;
using BasicDBManager.UnitOfWork;

namespace BasicDBManager.Services
{
    /// <summary>
    /// Example service demonstrating advanced Unit of Work usage
    /// with transactions across multiple entities
    /// </summary>
    public interface IProductCategoryService
    {
        Task<ProductDto> CreateProductWithCategoriesAsync(CreateProductDto productDto, List<int> categoryIds);
        Task<bool> BulkUpdateProductCategoriesAsync(int productId, List<int> newCategoryIds);
        Task<bool> DeleteProductAndItsRelationsAsync(int productId);
    }

    public class ProductCategoryService : IProductCategoryService
    {
        private readonly IUnitOfWork _unitOfWork;

        public ProductCategoryService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        /// <summary>
        /// Creates a product and assigns multiple categories in a single transaction
        /// </summary>
        public async Task<ProductDto> CreateProductWithCategoriesAsync(CreateProductDto productDto, List<int> categoryIds)
        {
            using var transaction = await _unitOfWork.BeginTransactionAsync();
            try
            {
                // Create the product
                var product = new Product
                {
                    ProductName = productDto.ProductName,
                    Description = productDto.Description,
                    Price = productDto.Price,
                    StockQuantity = productDto.StockQuantity
                };

                _unitOfWork.Products.Add(product);
                await _unitOfWork.SaveChangesAsync(); // Save to get the ProductId

                // Add category relationships
                foreach (var categoryId in categoryIds)
                {
                    var category = await _unitOfWork.Categories.GetByIdAsync(categoryId);
                    if (category != null)
                    {
                        product.Categories.Add(category);
                    }
                }

                await _unitOfWork.SaveChangesAsync(); // Save category relationships
                await _unitOfWork.CommitTransactionAsync();

                return MapToDto(product);
            }
            catch (Exception ex)
            {
                await _unitOfWork.RollbackTransactionAsync();
                Console.WriteLine($"Error in CreateProductWithCategoriesAsync: {ex.Message}");
                throw;
            }
        }

        /// <summary>
        /// Updates all category assignments for a product in a single transaction
        /// </summary>
        public async Task<bool> BulkUpdateProductCategoriesAsync(int productId, List<int> newCategoryIds)
        {
            using var transaction = await _unitOfWork.BeginTransactionAsync();
            try
            {
                var product = await _unitOfWork.Products.GetByIdForUpdateAsync(productId);
                if (product == null)
                    return false;

                // Clear existing categories
                product.Categories.Clear();

                // Add new categories
                foreach (var categoryId in newCategoryIds)
                {
                    var category = await _unitOfWork.Categories.GetByIdAsync(categoryId);
                    if (category != null)
                    {
                        product.Categories.Add(category);
                    }
                }

                await _unitOfWork.SaveChangesAsync();
                await _unitOfWork.CommitTransactionAsync();

                return true;
            }
            catch (Exception ex)
            {
                await _unitOfWork.RollbackTransactionAsync();
                Console.WriteLine($"Error in BulkUpdateProductCategoriesAsync: {ex.Message}");
                throw;
            }
        }

        /// <summary>
        /// Deletes a product and all its relationships in a single transaction
        /// </summary>
        public async Task<bool> DeleteProductAndItsRelationsAsync(int productId)
        {
            using var transaction = await _unitOfWork.BeginTransactionAsync();
            try
            {
                var product = await _unitOfWork.Products.GetByIdForUpdateAsync(productId);
                if (product == null)
                    return false;

                // Clear category relationships first
                product.Categories.Clear();
                await _unitOfWork.SaveChangesAsync();

                // Delete the product
                _unitOfWork.Products.Delete(product);
                await _unitOfWork.SaveChangesAsync();

                await _unitOfWork.CommitTransactionAsync();
                return true;
            }
            catch (Exception ex)
            {
                await _unitOfWork.RollbackTransactionAsync();
                Console.WriteLine($"Error in DeleteProductAndItsRelationsAsync: {ex.Message}");
                throw;
            }
        }

        private static ProductDto MapToDto(Product product)
        {
            return new ProductDto
            {
                ProductId = product.ProductId,
                ProductName = product.ProductName,
                Description = product.Description,
                Price = product.Price,
                StockQuantity = product.StockQuantity,
                CreatedAt = product.CreatedAt,
                Categories = product.Categories.Select(c => new CategoryDto
                {
                    CategoryId = c.CategoryId,
                    CategoryName = c.CategoryName,
                    CreatedAt = c.CreatedAt
                }).ToList(),
                CategoryNames = string.Join(", ", product.Categories.Select(c => c.CategoryName))
            };
        }
    }
}
