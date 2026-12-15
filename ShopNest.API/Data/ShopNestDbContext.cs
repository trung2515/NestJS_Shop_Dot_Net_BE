using Microsoft.EntityFrameworkCore;
using ShopNest.API.Models.Domain;

namespace ShopNest.API.Data
{
    public class ShopNestDbContext : DbContext
    {
        public ShopNestDbContext(DbContextOptions<ShopNestDbContext> dbContextOptions)
            : base(dbContextOptions)
        {
        }

        public DbSet<Category> Categories { get; set; }
        public DbSet<Product> Products { get; set; }
        public DbSet<ProductImage> ProductImages { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Category>(entity =>
            {
                entity.Property(c => c.Name).HasMaxLength(120);
                entity.HasIndex(c => c.Slug).IsUnique();
            });

            modelBuilder.Entity<Product>(entity =>
            {
                entity.Property(p => p.Name).HasMaxLength(180);
                entity.HasIndex(p => p.Slug).IsUnique();
                entity.Property(p => p.Price).HasPrecision(12, 2);   // numeric(12,2)
            });
        }
    }
}