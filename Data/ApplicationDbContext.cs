using Microsoft.EntityFrameworkCore;
using InventoryApp.Models;
using InventoryApp.Data;

namespace InventoryApp.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
        {
        }

        public DbSet<Product> Products { get; set; }
    
        
    protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            
                modelBuilder.Entity<Product>()
                     .HasIndex(p => p.SKU)
                     .IsUnique();


            modelBuilder.Entity<Product>().HasData(
           new Product { Id = 1, Name = "Flag", SKU = "SKU001", Category = "Electronics", Price = 9.99, QuantityInStock=50 ,  ReorderLevel=10, CreatedAt = new DateTime (2026, 1, 1) },
              new Product { Id = 2, Name = "USB-c Cable", SKU = "SKU002", Category = "Accessories", Price = 19.99, QuantityInStock=30 , ReorderLevel=5, CreatedAt = new DateTime (2026, 5, 5) },
                new Product { Id = 3, Name = "Desk Lamp", SKU = "SKU003", Category = "Home", Price = 29.99, QuantityInStock=20 , ReorderLevel=2, CreatedAt = new DateTime (2026, 6, 10) }
       );
        }
       
    }
    }
