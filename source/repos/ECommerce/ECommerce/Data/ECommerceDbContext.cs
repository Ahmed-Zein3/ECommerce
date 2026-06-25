using ECommerce.Entities;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace ECommerce.Data
{
    public class ECommerceDbContext : DbContext
    {
        public DbSet <Category> Categories => Set<Category>();
        public DbSet <Customer> Customers => Set<Customer>();
        public DbSet <Order> Orders => Set<Order>();
        public DbSet <Product> Products => Set<Product>();
        public DbSet <ShippingAddress> ShippingAddresses => Set<ShippingAddress>();
        public DbSet <OrderItem> OrderItems => Set<OrderItem>();


    public ECommerceDbContext(DbContextOptions<ECommerceDbContext> options)
    : base(options)
        {
        }


        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.ApplyConfigurationsFromAssembly(
                typeof(ECommerceDbContext).Assembly);

            base.OnModelCreating(modelBuilder);
        }
    }


}
