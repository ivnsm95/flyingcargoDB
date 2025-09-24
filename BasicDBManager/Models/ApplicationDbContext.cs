using Microsoft.EntityFrameworkCore;

namespace BasicDBManager.Models
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
        {
        }

        public DbSet<Product> Products { get; set; }
        public DbSet<Category> Categories { get; set; }
        public DbSet<ProductCategory> ProductCategories { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

                    modelBuilder.Entity<Product>(entity =>
                    {
                        entity.ToTable("Products");
                        entity.HasKey(e => e.ProductId);
                        entity.Property(e => e.ProductName).IsRequired();
                        entity.Property(e => e.Price).HasColumnType("decimal(18,2)");
                        
                        // M:N  - ProductCategories
                        entity.HasMany(p => p.Categories)
                              .WithMany(c => c.Products)
                              .UsingEntity<ProductCategory>(
                                  j => j.HasOne(pc => pc.Category)
                                        .WithMany(c => c.ProductCategories)
                                        .HasForeignKey(pc => pc.CategoryId),
                                  j => j.HasOne(pc => pc.Product)
                                        .WithMany(p => p.ProductCategories)
                                        .HasForeignKey(pc => pc.ProductId),
                                  j =>
                                  {
                                      j.ToTable("ProductCategories");
                                      j.HasKey(pc => new { pc.ProductId, pc.CategoryId });
                                  });
                    });

            modelBuilder.Entity<Category>(entity =>
            {
                entity.ToTable("Categories");
                entity.HasKey(e => e.CategoryId);
                entity.Property(e => e.CategoryName).IsRequired();
            });

        }
    }
}
