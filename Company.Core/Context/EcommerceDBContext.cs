using ECommerce.Data.Entities;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ECommerce.Data.Context
{
    public class EcommerceDBContext:DbContext
    {

        public EcommerceDBContext()
        {
        }
        public EcommerceDBContext(DbContextOptions<EcommerceDBContext> options) : base(options)
        {
        }
        public DbSet<User> Users { get; set; }
        public DbSet<Product> Products { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // UserName & Email unique
            modelBuilder.Entity<User>()
                .HasIndex(u => u.UserName)
                .IsUnique();

            modelBuilder.Entity<User>()
                .HasIndex(u => u.Email)
                .IsUnique();

            // ProductCode unique
            modelBuilder.Entity<Product>()
                .HasIndex(p => p.ProductCode)
                .IsUnique();

            // Relationship: One User -> Many Products
            modelBuilder.Entity<Product>()
                .HasOne(p => p.CreatedByUser)
                .WithMany(u => u.Products)
                .HasForeignKey(p => p.CreatedByUserId);
        }
    }
}
