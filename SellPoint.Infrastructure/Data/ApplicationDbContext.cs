using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using SellPoint.Core.Entities;
using SellPoint.Infrastructure.Entities;


namespace SellPoint.Infrastructure.Data
{

    public class ApplicationDbContext
    : IdentityDbContext<ApplicationUser>
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        // ===================== DbSets =====================

        public DbSet<Vendor> Vendors { get; set; }
        public DbSet<Customer> Customers { get; set; }
        public DbSet<Category> Categories { get; set; }
        public DbSet<Product> Products { get; set; }
        public DbSet<Order> Orders { get; set; }
        public DbSet<OrderItem> OrderItems { get; set; }
        public DbSet<Payment> Payments { get; set; }
        public DbSet<Invoice> Invoices { get; set; }
        public DbSet<Cart> Carts { get; set; }
        public DbSet<CartItem> CartItems { get; set; }
        public DbSet<Wishlist> Wishlists { get; set; }

        // ===================== Model Configuration =====================

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            // ---------- Vendor ----------
            builder.Entity<Vendor>(entity =>
            {
                entity.Property(v => v.StoreName)
                      .IsRequired()
                      .HasMaxLength(150);

               
            });

            // ---------- Customer ----------
            builder.Entity<Customer>(entity =>
            {
                entity.Property(c => c.FullName)
                      .IsRequired()
                      .HasMaxLength(150);

               
            });

            // ---------- Category ----------
            builder.Entity<Category>(entity =>
            {
                entity.Property(c => c.Name)
                      .IsRequired()
                      .HasMaxLength(100);
            });

            // ---------- Product ----------
            builder.Entity<Product>(entity =>
            {
                entity.Property(p => p.Name)
                      .IsRequired()
                      .HasMaxLength(200);

                entity.Property(p => p.Price)
                      .HasColumnType("decimal(18,2)");

                entity.Property(p => p.DiscountPrice)
                      .HasColumnType("decimal(18,2)");

                entity.HasOne(p => p.Category)
                      .WithMany(c => c.Products)
                      .HasForeignKey(p => p.CategoryId);

                entity.HasOne(p => p.Vendor)
                      .WithMany(v => v.Products)
                      .HasForeignKey(p => p.VendorId);
            });

            // ---------- Order ----------
            builder.Entity<Order>(entity =>
            {
                entity.Property(o => o.OrderNumber)
                      .IsRequired()
                      .HasMaxLength(50);

                entity.Property(o => o.SubTotal)
                      .HasColumnType("decimal(18,2)");

                entity.Property(o => o.TaxAmount)
                      .HasColumnType("decimal(18,2)");

                entity.Property(o => o.ShippingCharges)
                      .HasColumnType("decimal(18,2)");

                entity.Property(o => o.TotalAmount)
                      .HasColumnType("decimal(18,2)");

                entity.HasOne(o => o.Customer)
                      .WithMany(c => c.Orders)
                      .HasForeignKey(o => o.CustomerId);
            });

            // ---------- OrderItem ----------
            builder.Entity<OrderItem>(entity =>
            {
                entity.Property(oi => oi.UnitPrice)
                      .HasColumnType("decimal(18,2)");

                entity.Property(oi => oi.TotalPrice)
                      .HasColumnType("decimal(18,2)");

                entity.HasOne(oi => oi.Order)
                      .WithMany(o => o.OrderItems)
                      .HasForeignKey(oi => oi.OrderId);

                entity.HasOne(oi => oi.Product)
                      .WithMany(p => p.OrderItems)
                      .HasForeignKey(oi => oi.ProductId);
            });

            // ---------- Payment ----------
            builder.Entity<Payment>(entity =>
            {
                entity.Property(p => p.Amount)
                      .HasColumnType("decimal(18,2)");

                entity.HasOne(p => p.Order)
                      .WithOne(o => o.Payment)
                      .HasForeignKey<Payment>(p => p.OrderId);
            });

            // ---------- Invoice ----------
            builder.Entity<Invoice>(entity =>
            {
                entity.HasOne(i => i.Order)
                      .WithOne(o => o.Invoice)
                      .HasForeignKey<Invoice>(i => i.OrderId);
            });

            // ---------- Cart ----------
            builder.Entity<Cart>(entity =>
            {
                entity.Property(c => c.UserId)
                      .IsRequired();

                entity.Property(c => c.IsActive)
                      .HasDefaultValue(true);

                entity.Property(c => c.CreatedAt)
                      .HasDefaultValueSql("GETUTCDATE()");
            });

            // ---------- CartItem ----------
            builder.Entity<CartItem>(entity =>
            {
                entity.HasOne(ci => ci.Cart)
                      .WithMany(c => c.Items)
                      .HasForeignKey(ci => ci.CartId)
                      .OnDelete(DeleteBehavior.Cascade);

                entity.HasOne(ci => ci.Product)
                      .WithMany()
                      .HasForeignKey(ci => ci.ProductId)
                      .OnDelete(DeleteBehavior.Restrict);
            });

        }
    }

}
