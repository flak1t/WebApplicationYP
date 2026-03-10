using Microsoft.EntityFrameworkCore;
using OurDecor.Models;

namespace OurDecor.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options) 
        {
        }

        public DbSet<ProductType> ProductTypes { get; set; }
        public DbSet<MaterialType> MaterialTypes { get; set; }
        public DbSet<Product> Products { get; set; }
        public DbSet<Material> Materials { get; set; }
        public DbSet<ProductMaterial> ProductMaterials { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            

            modelBuilder.Entity<ProductMaterial>()
                .HasIndex(pm => new { pm.ProductId, pm.MaterialId }).IsUnique();

            modelBuilder.Entity<Product>()
               .HasOne(p => p.ProductType)
               .WithMany(pt => pt.Products)
               .HasForeignKey(p => p.ProductTypeId)
               .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Material>()
                .HasOne(m => m.MaterialType)
                .WithMany(mt => mt.Materials)
                .HasForeignKey(m => m.MaterialTypeId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<ProductMaterial>()
                .HasOne(pm => pm.Product)
                .WithMany(p => p.ProductMaterials)
                .HasForeignKey(pm => pm.ProductId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<ProductMaterial>()
                .HasOne(pm => pm.Material)
                .WithMany(m => m.ProductMaterials)
                .HasForeignKey(pm => pm.MaterialId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<ProductType>(en =>
            {
                en.HasData(
                    new ProductType { Id = 1, Name = "Декоративные обои", Coefficient = 5.5m },
                    new ProductType { Id = 2, Name = "Фотообои", Coefficient = 7.54m },
                    new ProductType { Id = 3, Name = "Обои под покрску", Coefficient = 3.25m }
                    
                );
            });
        }
    }
}
