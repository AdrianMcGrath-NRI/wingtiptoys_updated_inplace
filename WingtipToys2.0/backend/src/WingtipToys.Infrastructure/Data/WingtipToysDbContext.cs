using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using WingtipToys.Core.Entities;

namespace WingtipToys.Infrastructure.Data;

public class WingtipToysDbContext : IdentityDbContext<ApplicationUser>
{
    public WingtipToysDbContext(DbContextOptions<WingtipToysDbContext> options)
        : base(options)
    {
    }

    public DbSet<Product> Products { get; set; } = null!;
    public DbSet<Category> Categories { get; set; } = null!;
    public DbSet<CartItem> CartItems { get; set; } = null!;
    public DbSet<Order> Orders { get; set; } = null!;
    public DbSet<OrderDetail> OrderDetails { get; set; } = null!;

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Product configuration
        modelBuilder.Entity<Product>(entity =>
        {
            entity.HasKey(e => e.ProductID);
            entity.Property(e => e.ProductName).IsRequired().HasMaxLength(100);
            entity.Property(e => e.Description).IsRequired().HasMaxLength(10000);
            entity.Property(e => e.ImagePath).HasMaxLength(500);
            
            entity.HasOne(p => p.Category)
                .WithMany(c => c.Products)
                .HasForeignKey(p => p.CategoryID)
                .OnDelete(DeleteBehavior.SetNull);
        });

        // Category configuration
        modelBuilder.Entity<Category>(entity =>
        {
            entity.HasKey(e => e.CategoryID);
            entity.Property(e => e.CategoryName).IsRequired().HasMaxLength(100);
            entity.Property(e => e.Description).HasMaxLength(1000);
        });

        // CartItem configuration
        modelBuilder.Entity<CartItem>(entity =>
        {
            entity.HasKey(e => e.ItemId);
            entity.Property(e => e.CartId).IsRequired().HasMaxLength(128);
            entity.Property(e => e.DateCreated).HasDefaultValueSql("GETDATE()");

            entity.HasOne(c => c.Product)
                .WithMany()
                .HasForeignKey(c => c.ProductId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        // Order configuration
        modelBuilder.Entity<Order>(entity =>
        {
            entity.HasKey(e => e.OrderId);
            entity.Property(e => e.OrderDate).HasDefaultValueSql("GETDATE()");
            entity.Property(e => e.Username).HasMaxLength(256);
            entity.Property(e => e.FirstName).IsRequired().HasMaxLength(160);
            entity.Property(e => e.LastName).IsRequired().HasMaxLength(160);
            entity.Property(e => e.Address).IsRequired().HasMaxLength(70);
            entity.Property(e => e.City).IsRequired().HasMaxLength(40);
            entity.Property(e => e.State).IsRequired().HasMaxLength(40);
            entity.Property(e => e.PostalCode).IsRequired().HasMaxLength(10);
            entity.Property(e => e.Country).IsRequired().HasMaxLength(40);
            entity.Property(e => e.Phone).HasMaxLength(24);
            entity.Property(e => e.Email).IsRequired().HasMaxLength(256);
            entity.Property(e => e.PaymentTransactionId).HasMaxLength(256);
            entity.Property(e => e.Total).HasColumnType("decimal(18,2)");
        });

        // OrderDetail configuration
        modelBuilder.Entity<OrderDetail>(entity =>
        {
            entity.HasKey(e => e.OrderDetailId);
            entity.Property(e => e.Username).HasMaxLength(256);

            entity.HasOne(od => od.Order)
                .WithMany(o => o.OrderDetails)
                .HasForeignKey(od => od.OrderId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasOne(od => od.Product)
                .WithMany()
                .HasForeignKey(od => od.ProductId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        // Seed data
        SeedData(modelBuilder);
    }

    private void SeedData(ModelBuilder modelBuilder)
    {
        // Seed Categories
        modelBuilder.Entity<Category>().HasData(
            new Category { CategoryID = 1, CategoryName = "Cars", Description = "Toy Cars" },
            new Category { CategoryID = 2, CategoryName = "Planes", Description = "Toy Planes" },
            new Category { CategoryID = 3, CategoryName = "Trucks", Description = "Toy Trucks" },
            new Category { CategoryID = 4, CategoryName = "Boats", Description = "Toy Boats" },
            new Category { CategoryID = 5, CategoryName = "Rockets", Description = "Toy Rockets" }
        );

        // Seed Products
        modelBuilder.Entity<Product>().HasData(
            // Cars
            new Product { ProductID = 1, ProductName = "Convertible Car", Description = "Fast convertible car with working wheels.", ImagePath = "carconvert.png", UnitPrice = 22.50, CategoryID = 1 },
            new Product { ProductID = 2, ProductName = "Old-time Car", Description = "Classic old-time car with vintage design.", ImagePath = "carearly.png", UnitPrice = 15.95, CategoryID = 1 },
            new Product { ProductID = 3, ProductName = "Fast Car", Description = "Sleek fast car with racing stripes.", ImagePath = "carfast.png", UnitPrice = 32.99, CategoryID = 1 },
            new Product { ProductID = 4, ProductName = "Super Fast Car", Description = "Super fast car with turbo boost.", ImagePath = "carfaster.png", UnitPrice = 8.50, CategoryID = 1 },
            new Product { ProductID = 5, ProductName = "Old Style Racer", Description = "Old style racing car.", ImagePath = "carracer.png", UnitPrice = 34.95, CategoryID = 1 },
            
            // Planes
            new Product { ProductID = 6, ProductName = "Ace Plane", Description = "Ace fighter plane with realistic details.", ImagePath = "planeace.png", UnitPrice = 95.00, CategoryID = 2 },
            new Product { ProductID = 7, ProductName = "Glider", Description = "Smooth gliding plane.", ImagePath = "planeglider.png", UnitPrice = 4.95, CategoryID = 2 },
            new Product { ProductID = 8, ProductName = "Paper Plane", Description = "Simple paper plane design.", ImagePath = "planepaper.png", UnitPrice = 2.95, CategoryID = 2 },
            new Product { ProductID = 9, ProductName = "Propeller Plane", Description = "Classic propeller plane.", ImagePath = "planeprop.png", UnitPrice = 75.00, CategoryID = 2 },
            new Product { ProductID = 10, ProductName = "Early Plane", Description = "Early model airplane.", ImagePath = "planeearly.png", UnitPrice = 44.95, CategoryID = 2 },
            
            // Trucks
            new Product { ProductID = 11, ProductName = "Big Truck", Description = "Large truck with working dump bed.", ImagePath = "truckbig.png", UnitPrice = 29.99, CategoryID = 3 },
            new Product { ProductID = 12, ProductName = "Fire Truck", Description = "Fire truck with ladder and hose.", ImagePath = "truckfire.png", UnitPrice = 26.00, CategoryID = 3 },
            
            // Boats
            new Product { ProductID = 13, ProductName = "Sail Boat", Description = "Beautiful sail boat with cloth sails.", ImagePath = "boatsail.png", UnitPrice = 42.95, CategoryID = 4 },
            new Product { ProductID = 14, ProductName = "Paddle Boat", Description = "Classic paddle boat.", ImagePath = "boatpaddle.png", UnitPrice = 29.95, CategoryID = 4 },
            
            // Rockets
            new Product { ProductID = 15, ProductName = "Rocket X", Description = "Powerful rocket with launch pad.", ImagePath = "rocketx.png", UnitPrice = 179.95, CategoryID = 5 },
            new Product { ProductID = 16, ProductName = "Rocket Y", Description = "Advanced rocket with multiple stages.", ImagePath = "rockety.png", UnitPrice = 189.95, CategoryID = 5 }
        );
    }
}
