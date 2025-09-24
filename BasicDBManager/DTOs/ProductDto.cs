using System.ComponentModel.DataAnnotations;

namespace BasicDBManager.DTOs
{
    public class ProductDto
    {
        public int ProductId { get; set; }
        public string ProductName { get; set; } = string.Empty;
        public string? Description { get; set; }
        public decimal Price { get; set; }
        public int StockQuantity { get; set; }
        public DateTime CreatedAt { get; set; }
        public List<CategoryDto> Categories { get; set; } = new List<CategoryDto>();
        public string? CategoryNames { get; set; } // Comma-separated category names for display
        
        // Visual feedback properties
        public RowState RowState { get; set; } = RowState.Unchanged;
        
        // Display properties
        public string DisplayId => ProductId < 0 ? "NEW" : ProductId.ToString();
    }

    public enum RowState
    {
        Unchanged,  // Normal color
        Modified,   // Yellow background
        New,        // Green background
        Deleted     // Red background (strikethrough)
    }

    public class CreateProductDto
    {
        [Required]
        [StringLength(100, MinimumLength = 1)]
        public string ProductName { get; set; } = string.Empty;

        [StringLength(500)]
        public string? Description { get; set; }

        [Required]
        [Range(0.01, double.MaxValue, ErrorMessage = "Price must be greater than 0")]
        public decimal Price { get; set; }

        [Required]
        [Range(0, int.MaxValue, ErrorMessage = "Stock must be non-negative")]
        public int StockQuantity { get; set; }

        public List<int> CategoryIds { get; set; } = new List<int>();
    }

    public class UpdateProductDto
    {
        [Required]
        [StringLength(100, MinimumLength = 1)]
        public string ProductName { get; set; } = string.Empty;

        [StringLength(500)]
        public string? Description { get; set; }

        [Required]
        [Range(0.01, double.MaxValue, ErrorMessage = "Price must be greater than 0")]
        public decimal Price { get; set; }

        [Required]
        [Range(0, int.MaxValue, ErrorMessage = "Stock must be non-negative")]
        public int StockQuantity { get; set; }

        public List<int> CategoryIds { get; set; } = new List<int>();
    }

    public class CategoryDto
    {
        public int CategoryId { get; set; }
        public string CategoryName { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; }
    }

    public class CreateCategoryDto
    {
        [Required]
        [StringLength(100, MinimumLength = 1)]
        public string CategoryName { get; set; } = string.Empty;
    }
}
