using Microsoft.EntityFrameworkCore;
using System.Reflection.Emit;
using Velmora.Data.Entities;

namespace Velmora.Data.Context
{
    public class VelomraContext : DbContext
    {
        public VelomraContext(DbContextOptions options) : base(options)
        {
        }

        protected VelomraContext()
        {
        }

        public DbSet<PendingUser> PendingUsers { get; set; }
        public DbSet<Otp> Otps { get; set; }
        public DbSet<AppUser> Users { get; set; }
        public DbSet<Product> Products { get; set; }
        public DbSet<Category> Categories { get; set; }
        public DbSet<Order> Orders { get; set; }
        public DbSet<OrderItem> OrderItems { get; set; }


        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<AppUser>()
                .HasIndex(user => user.Email)
                .IsUnique();

            modelBuilder.Entity<AppUser>()
                .Property(user => user.Email)
                .HasMaxLength(256);

            modelBuilder.Entity<AppUser>()
                .Property(user => user.FullName)
                .HasMaxLength(120);

            modelBuilder.Entity<AppUser>()
                .HasMany(user => user.Orders)
                .WithOne(order => order.AppUser)
                .HasForeignKey(order => order.AppUserId);

            modelBuilder.Entity<Order>()
                .HasMany(order => order.Items)
                .WithOne(item => item.Order)
                .HasForeignKey(item => item.OrderId);

            modelBuilder.Entity<Order>()
                .Property(order => order.Total)
                .HasColumnType("decimal(18,2)");

            modelBuilder.Entity<OrderItem>()
                .HasOne(item => item.Product)
                .WithMany()
                .HasForeignKey(item => item.ProductId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<OrderItem>()
                .Property(item => item.UnitPrice)
                .HasColumnType("decimal(18,2)");

            modelBuilder.Entity<OrderItem>()
                .Property(item => item.LineTotal)
                .HasColumnType("decimal(18,2)");

            modelBuilder.Entity<Category>()
                .HasMany(c => c.Products)
                .WithOne(p => p.category)
                .HasForeignKey(p => p.CategoryId);


            modelBuilder.Entity<Product>()
                .HasOne(p => p.category)
                .WithMany(c => c.Products)
                .HasForeignKey(p => p.CategoryId);

            modelBuilder.Entity<Product>()
                .Property(product => product.Price)
                .HasColumnType("decimal(18,2)");
            modelBuilder.Entity<Category>().HasData(
               new Category { Id = 1, Name = "Accessories" });
            modelBuilder.Entity<Product>().HasData(
                new Product
                {
                    Id = 1,
                    Name = "Leather Wallet",
                    Description = "A stylish leather wallet with multiple compartments.",
                    Price = 49.99m,
                    ImageUrl = "https://example.com/images/wallet.jpg",
                    CategoryId = 1
                },
                new Product
                {
                    Id = 2,
                    Name = "Sunglasses",
                    Description = "Trendy sunglasses with UV protection.",
                    Price = 79.99m,
                    ImageUrl = "https://example.com/images/sunglasses.jpg",
                    CategoryId = 1
                }
            );

        }

    }
}