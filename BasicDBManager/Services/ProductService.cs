using BasicDBManager.DTOs;
using BasicDBManager.Models;
using BasicDBManager.UnitOfWork;

namespace BasicDBManager.Services
{
    public class ProductService : IProductService
    {
        private readonly IUnitOfWork _unitOfWork;

        public ProductService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<IEnumerable<ProductDto>> GetAllProductsAsync()
        {
            try
            {
                var products = await _unitOfWork.Products.GetAllAsync();
                return products.Select(MapToDto);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error in ProductService.GetAllProductsAsync: {ex.Message}");
                Console.WriteLine($"Stack trace: {ex.StackTrace}");
                throw;
            }
        }

        public async Task<ProductDto?> GetProductByIdAsync(int id)
        {
            var product = await _unitOfWork.Products.GetByIdAsync(id);
            return product != null ? MapToDto(product) : null;
        }

        public async Task<ProductDto> CreateProductAsync(CreateProductDto createProductDto)
        {
            var product = new Product
            {
                ProductName = createProductDto.ProductName,
                Description = createProductDto.Description,
                Price = createProductDto.Price,
                StockQuantity = createProductDto.StockQuantity
            };

            _unitOfWork.Products.Add(product);
            
            // Handle category assignments
            foreach (var categoryId in createProductDto.CategoryIds)
            {
                var category = await _unitOfWork.Categories.GetByIdAsync(categoryId);
                if (category != null)
                {
                    product.Categories.Add(category);
                }
            }
            
            await _unitOfWork.SaveChangesAsync();
            
            return MapToDto(product);
        }

        public async Task<ProductDto?> UpdateProductAsync(int id, UpdateProductDto updateProductDto)
        {
            var existingProduct = await _unitOfWork.Products.GetByIdForUpdateAsync(id);
            if (existingProduct == null)
                return null;

            // Update product properties
            existingProduct.ProductName = updateProductDto.ProductName;
            existingProduct.Description = updateProductDto.Description;
            existingProduct.Price = updateProductDto.Price;
            existingProduct.StockQuantity = updateProductDto.StockQuantity;

            // Update category assignments
            existingProduct.Categories.Clear();
            foreach (var categoryId in updateProductDto.CategoryIds)
            {
                var category = await _unitOfWork.Categories.GetByIdAsync(categoryId);
                if (category != null)
                {
                    existingProduct.Categories.Add(category);
                }
            }

            _unitOfWork.Products.Update(existingProduct);
            await _unitOfWork.SaveChangesAsync();
            
            return MapToDto(existingProduct);
        }

        public async Task<bool> DeleteProductAsync(int id)
        {
            var product = await _unitOfWork.Products.GetByIdForUpdateAsync(id);
            if (product == null)
                return false;

            _unitOfWork.Products.Delete(product);
            await _unitOfWork.SaveChangesAsync();
            
            return true;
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
