using BasicDBManager.DTOs;
using BasicDBManager.Models;
using BasicDBManager.UnitOfWork;
using Microsoft.EntityFrameworkCore;

namespace BasicDBManager.Services
{
    public interface IUnitOfWorkManager
    {
        Task<List<ProductDto>> GetProductsAsync();
        Task<ProductDto?> GetProductByIdAsync(int id);
        Task<ProductDto> CreateProductAsync(CreateProductDto createProductDto);
        Task<ProductDto?> UpdateProductAsync(int id, UpdateProductDto updateProductDto);
        Task<bool> DeleteProductAsync(int id);
        Task<List<CategoryDto>> GetCategoriesAsync();
        Task<CategoryDto?> GetCategoryByIdAsync(int id);
        Task<CategoryDto> CreateCategoryAsync(CreateCategoryDto createCategoryDto);
        Task<bool> DeleteCategoryAsync(int id);
        Task<bool> SaveAllChangesAsync();
        Task<bool> DiscardAllChangesAsync();
        bool HasUnsavedChanges { get; }
    }

    public class UnitOfWorkManager : IUnitOfWorkManager
    {
        private readonly IServiceProvider _serviceProvider;
        private readonly List<PendingOperation> _pendingOperations = new List<PendingOperation>();
        private List<ProductDto>? _cachedProducts;
        private List<CategoryDto>? _cachedCategories;
        private int _nextTempId = -1; // For temporary IDs

        public bool HasUnsavedChanges => _pendingOperations.Any();

        public UnitOfWorkManager(IServiceProvider serviceProvider)
        {
            _serviceProvider = serviceProvider;
        }

        private IUnitOfWork CreateUnitOfWork()
        {
            // Create a new scope for each Unit of Work operation
            var scope = _serviceProvider.CreateScope();
            return scope.ServiceProvider.GetRequiredService<IUnitOfWork>();
        }

        public async Task<List<ProductDto>> GetProductsAsync()
        {
            if (_cachedProducts == null)
            {
                using var unitOfWork = CreateUnitOfWork();
                var products = await unitOfWork.Products.GetAllAsync();
                _cachedProducts = products.Select(p => 
                {
                    var dto = MapToDto(p);
                    dto.RowState = RowState.Unchanged; // Ensure initial state is unchanged
                    return dto;
                }).ToList();
            }
            return _cachedProducts;
        }

        public async Task<ProductDto?> GetProductByIdAsync(int id)
        {
            var products = await GetProductsAsync();
            return products.FirstOrDefault(p => p.ProductId == id);
        }

        public Task<ProductDto> CreateProductAsync(CreateProductDto createProductDto)
        {
            var tempId = _nextTempId--;
            var product = new Product
            {
                ProductName = createProductDto.ProductName,
                Description = createProductDto.Description,
                Price = createProductDto.Price,
                StockQuantity = createProductDto.StockQuantity,
                CreatedAt = DateTime.UtcNow
            };

            // Add to pending operations
            _pendingOperations.Add(new PendingOperation
            {
                Type = OperationType.Create,
                EntityType = typeof(Product),
                Entity = product,
                CreateDto = createProductDto,
                TempId = tempId
            });

            // Update cache
            var dto = MapToDto(product, tempId);
            dto.RowState = RowState.New; // Mark as new
            if (_cachedProducts != null)
            {
                _cachedProducts.Add(dto);
            }

            return Task.FromResult(dto);
        }

        public async Task<ProductDto?> UpdateProductAsync(int id, UpdateProductDto updateProductDto)
        {
            var tempOp = _pendingOperations.FirstOrDefault(op => 
                op.Type == OperationType.Create && op.TempId == id);
            
            if (tempOp != null)
            {

                var product = (Product)tempOp.Entity;
                product.ProductName = updateProductDto.ProductName;
                product.Description = updateProductDto.Description;
                product.Price = updateProductDto.Price;
                product.StockQuantity = updateProductDto.StockQuantity;

                if (_cachedProducts != null)
                {
                    var cached = _cachedProducts.FirstOrDefault(p => p.ProductId == id);
                    if (cached != null)
                    {
                        cached.ProductName = updateProductDto.ProductName;
                        cached.Description = updateProductDto.Description;
                        cached.Price = updateProductDto.Price;
                        cached.StockQuantity = updateProductDto.StockQuantity;
                        cached.RowState = RowState.New; // Still new since it's temporary
                    }
                }

                var tempResult = MapToDto(product);
                tempResult.RowState = RowState.New; // Still new since it's temporary
                return tempResult;
            }

            using var unitOfWork = CreateUnitOfWork();
            var existingProduct = await unitOfWork.Products.GetByIdForUpdateAsync(id);
            if (existingProduct == null)
                return null;

            var productCopy = new Product
            {
                ProductId = existingProduct.ProductId,
                ProductName = updateProductDto.ProductName,
                Description = updateProductDto.Description,
                Price = updateProductDto.Price,
                StockQuantity = updateProductDto.StockQuantity,
                CreatedAt = existingProduct.CreatedAt
            };

            foreach (var categoryId in updateProductDto.CategoryIds)
            {
                var category = await unitOfWork.Categories.GetByIdAsync(categoryId);
                if (category != null)
                {
                    productCopy.Categories.Add(category);
                }
            }

            _pendingOperations.Add(new PendingOperation
            {
                Type = OperationType.Update,
                EntityType = typeof(Product),
                Entity = productCopy,
                UpdateDto = updateProductDto,
                OriginalId = id
            });

            // Update cache
            if (_cachedProducts != null)
            {
                var cached = _cachedProducts.FirstOrDefault(p => p.ProductId == id);
                if (cached != null)
                {
                    cached.ProductName = updateProductDto.ProductName;
                    cached.Description = updateProductDto.Description;
                    cached.Price = updateProductDto.Price;
                    cached.StockQuantity = updateProductDto.StockQuantity;
                    cached.Categories = productCopy.Categories.Select(MapToDto).ToList();
                    cached.CategoryNames = string.Join(", ", cached.Categories.Select(c => c.CategoryName));
                    cached.RowState = RowState.Modified; // Mark as modified
                }
            }

            var updateResult = MapToDto(productCopy);
            updateResult.RowState = RowState.Modified; // Mark as modified
            return updateResult;
        }

        public async Task<bool> DeleteProductAsync(int id)
        {
            var tempOp = _pendingOperations.FirstOrDefault(op => 
                op.Type == OperationType.Create && op.TempId == id);
            
            if (tempOp != null)
            {
                _pendingOperations.Remove(tempOp);
                if (_cachedProducts != null)
                {
                    var cached = _cachedProducts.FirstOrDefault(p => p.ProductId == id);
                    if (cached != null)
                    {
                        cached.RowState = RowState.Deleted; // Mark as deleted
                    }
                }
                
                return true;
            }

            using var unitOfWork = CreateUnitOfWork();
            var product = await unitOfWork.Products.GetByIdForUpdateAsync(id);

            if (product == null)
                return false;
            _pendingOperations.Add(new PendingOperation
            {
                Type = OperationType.Delete,
                EntityType = typeof(Product),
                Entity = product,
                OriginalId = id
            });

            if (_cachedProducts != null)
            {
                var cached = _cachedProducts.FirstOrDefault(p => p.ProductId == id);
                if (cached != null)
                {
                    cached.RowState = RowState.Deleted; // Mark as deleted
                }
            }

            return true;
        }

        public async Task<List<CategoryDto>> GetCategoriesAsync()
        {
            if (_cachedCategories == null)
            {
                using var unitOfWork = CreateUnitOfWork();
                var categories = await unitOfWork.Categories.GetAllAsync();
                _cachedCategories = categories.Select(MapToDto).ToList();
            }
            return _cachedCategories;
        }

        public async Task<CategoryDto?> GetCategoryByIdAsync(int id)
        {
            var categories = await GetCategoriesAsync();
            return categories.FirstOrDefault(c => c.CategoryId == id);
        }

        public Task<CategoryDto> CreateCategoryAsync(CreateCategoryDto createCategoryDto)
        {
            var tempId = _nextTempId--;
            var category = new Category
            {
                CategoryId = tempId, // Temporary negative ID
                CategoryName = createCategoryDto.CategoryName,
                CreatedAt = DateTime.UtcNow
            };

            _pendingOperations.Add(new PendingOperation
            {
                Type = OperationType.Create,
                EntityType = typeof(Category),
                Entity = category,
                CreateDto = createCategoryDto,
                TempId = tempId
            });

            var dto = MapToDto(category);
            if (_cachedCategories != null)
            {
                _cachedCategories.Add(dto);
            }

            return Task.FromResult(dto);
        }

        public async Task<bool> DeleteCategoryAsync(int id)
        {
            var tempOp = _pendingOperations.FirstOrDefault(op => 
                op.Type == OperationType.Create && op.TempId == id);
            
            if (tempOp != null)
            {
                _pendingOperations.Remove(tempOp);
                
                if (_cachedCategories != null)
                {
                    _cachedCategories.RemoveAll(c => c.CategoryId == id);
                }
                
                return true;
            }

            using var unitOfWork = CreateUnitOfWork();
            var category = await unitOfWork.Categories.GetByIdForUpdateAsync(id);
            if (category == null)
                return false;

            _pendingOperations.Add(new PendingOperation
            {
                Type = OperationType.Delete,
                EntityType = typeof(Category),
                Entity = category,
                OriginalId = id
            });

            if (_cachedCategories != null)
            {
                _cachedCategories.RemoveAll(c => c.CategoryId == id);
            }

            return true;
        }

        public async Task<bool> SaveAllChangesAsync()
        {
            if (!_pendingOperations.Any())
            {
                return false; // No changes to save
            }

            try
            {
                using var unitOfWork = CreateUnitOfWork();
                using var transaction = await unitOfWork.BeginTransactionAsync();

                try
                {
					// Pre-create Category entities for any temporary categories so that
					// products and updates can reference them within the same transaction
					var tempCategoryMap = new Dictionary<int, Category>();
					foreach (var catOp in _pendingOperations.Where(o => o.Type == OperationType.Create && o.EntityType == typeof(Category)))
					{
						var originalCategory = (Category)catOp.Entity;
						var newCategory = new Category
						{
							CategoryName = originalCategory.CategoryName,
							CreatedAt = originalCategory.CreatedAt
						};
						unitOfWork.Categories.Add(newCategory);
						if (catOp.TempId.HasValue)
						{
							tempCategoryMap[catOp.TempId.Value] = newCategory;
						}
					}

					// Process all pending operations
                    foreach (var operation in _pendingOperations)
                    {
                        switch (operation.Type)
                        {
                            case OperationType.Create:
                                if (operation.EntityType == typeof(Product))
                                {
                                    var originalProduct = (Product)operation.Entity;
                                    var newProduct = new Product
                                    {
                                        ProductName = originalProduct.ProductName,
                                        Description = originalProduct.Description,
                                        Price = originalProduct.Price,
                                        StockQuantity = originalProduct.StockQuantity,
                                        CreatedAt = originalProduct.CreatedAt
                                    };
                                    
                                    unitOfWork.Products.Add(newProduct);
                                    
									// Handle category assignments for new products
									if (operation.CreateDto is CreateProductDto createDto)
									{
										foreach (var categoryId in createDto.CategoryIds)
										{
											Category? categoryToAssign = null;
											if (tempCategoryMap.TryGetValue(categoryId, out var tempCat))
											{
												categoryToAssign = tempCat;
											}
											else
											{
												categoryToAssign = await unitOfWork.Categories.GetByIdAsync(categoryId);
											}

											if (categoryToAssign != null)
											{
												newProduct.Categories.Add(categoryToAssign);
											}
										}
									}
                                }
								else if (operation.EntityType == typeof(Category))
								{

								}
                                break;

                            case OperationType.Update:
                                if (operation.EntityType == typeof(Product))
                                {
                                    var product = (Product)operation.Entity;
                                    
									// Get the existing product and update it
									var existingProduct = await unitOfWork.Products.GetByIdForUpdateAsync(operation.OriginalId ?? 0);
                                        if (existingProduct != null)
                                        {
                                            existingProduct.ProductName = product.ProductName;
                                            existingProduct.Description = product.Description;
                                            existingProduct.Price = product.Price;
                                            existingProduct.StockQuantity = product.StockQuantity;

											existingProduct.Categories.Clear();
											if (operation.UpdateDto is UpdateProductDto updateDto)
											{
												foreach (var categoryId in updateDto.CategoryIds)
												{
													Category? existingCategory = null;
													if (tempCategoryMap.TryGetValue(categoryId, out var tempCat))
													{
														existingCategory = tempCat;
													}
													else
													{
														existingCategory = await unitOfWork.Categories.GetByIdAsync(categoryId);
													}

													if (existingCategory != null)
													{
														existingProduct.Categories.Add(existingCategory);
													}
												}
											}
											else
											{
												// Fallback 
												foreach (var category in product.Categories)
												{
													var existingCategory = await unitOfWork.Categories.GetByIdAsync(category.CategoryId);
													if (existingCategory != null)
													{
														existingProduct.Categories.Add(existingCategory);
													}
												}
											}

                                        unitOfWork.Products.Update(existingProduct);
                                    }
                                }
                                break;

                            case OperationType.Delete:
                                if (operation.EntityType == typeof(Product))
                                {
                                    var product = await unitOfWork.Products.GetByIdForUpdateAsync(operation.OriginalId ?? 0);
                                    if (product != null)
                                    {
                                        unitOfWork.Products.Delete(product);
                                    }
                                }
                                else if (operation.EntityType == typeof(Category))
                                {
                                    var category = await unitOfWork.Categories.GetByIdForUpdateAsync(operation.OriginalId ?? 0);
                                    if (category != null)
                                    {
                                        unitOfWork.Categories.Delete(category);
                                    }
                                }
                                break;
                        }
                    }

                    await unitOfWork.SaveChangesAsync();
                    await unitOfWork.CommitTransactionAsync();

                    // Clear pending 
                    _pendingOperations.Clear();
                    _cachedProducts = null;
                    _cachedCategories = null;

                    return true;
                }
                catch
                {
                    await unitOfWork.RollbackTransactionAsync();
                    throw;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error in UnitOfWorkManager.SaveAllChangesAsync: {ex.Message}");
                return false;
            }
        }

        public Task<bool> DiscardAllChangesAsync()
        {
            try
            {
                _pendingOperations.Clear();
                _cachedProducts = null;
                _cachedCategories = null;

                return Task.FromResult(true);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error in UnitOfWorkManager.DiscardAllChangesAsync: {ex.Message}");
                return Task.FromResult(false);
            }
        }

        private static ProductDto MapToDto(Product product, int? tempId = null)
        {
            return new ProductDto
            {
                ProductId = product.ProductId <= 0 && tempId.HasValue ? tempId.Value : product.ProductId, // Use tempId for new products, real ID for existing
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
                CategoryNames = string.Join(", ", product.Categories.Select(c => c.CategoryName)),
                RowState = RowState.Unchanged // Default to unchanged, will be overridden by calling code
            };
        }

        private static CategoryDto MapToDto(Category category)
        {
            return new CategoryDto
            {
                CategoryId = category.CategoryId,
                CategoryName = category.CategoryName,
                CreatedAt = category.CreatedAt
            };
        }


        private enum OperationType { Create, Update, Delete }

        private class PendingOperation
        {
            public OperationType Type { get; set; }
            public Type EntityType { get; set; } = null!;
            public object Entity { get; set; } = null!;
            public object? CreateDto { get; set; }
            public object? UpdateDto { get; set; }
            public int? TempId { get; set; } // For temporary 
            public int? OriginalId { get; set; } // For existing 
        }
    }
}
