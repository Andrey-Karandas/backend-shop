using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using WebAPI.Models.Entities;

namespace WebAPI.DataAccess
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) {}
        public DbSet<Product> Products { get; set; }
        public DbSet<Customer> Customers { get; set; }
        public DbSet<Basket> Baskets { get; set; }
        public DbSet<BasketDetails> BasketDetails { get; set; }

    }
}
