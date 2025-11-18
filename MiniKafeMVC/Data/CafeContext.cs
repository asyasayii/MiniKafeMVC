using Microsoft.EntityFrameworkCore;
using MiniKafeMVC.Models;

namespace MiniKafeMVC.Data
{
    public class CafeContext(DbContextOptions<CafeContext> options) : DbContext(options)
    {
        public DbSet<Product> Products { get; set; }
        public DbSet<Table> Tables { get; set; }
        public DbSet<Order> Orders { get; set; }
        public DbSet<OrderItem> OrderItems { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            modelBuilder.Entity<Product>().HasData(
                new Product { Id = 1, Name = "Kahve", Price = 45, Category = "İçecek" },
                new Product { Id = 2, Name = "Çay", Price = 25, Category = "İçecek" },
                new Product { Id = 3, Name = "Kek", Price = 50, Category = "Tatlı" }
            );

            modelBuilder.Entity<Table>().HasData(
                new Table { Id = 1, Name = "Masa 1", Status = "Boş" },
                new Table { Id = 2, Name = "Masa 2", Status = "Boş" },
                new Table { Id = 3, Name = "Masa 3", Status = "Boş" }
            );
        }
    }
}