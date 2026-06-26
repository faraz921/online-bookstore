using Microsoft.EntityFrameworkCore;
using bookstore.Models;

namespace bookstore.Data
{
    public class myContext : DbContext
    {
        public myContext(DbContextOptions<myContext> options) : base(options)
        {
        }

        public DbSet<Admin> tbl_admin { get; set; }
        public DbSet<Customer> tbl_customer { get; set; }
        public DbSet<Category> tbl_category { get; set; }
        public DbSet<Product> tbl_product { get; set; }
        public DbSet<Order> tbl_orders { get; set; }
        public DbSet<OrderDetail> tbl_order_details { get; set; }
        public DbSet<Cart> tbl_cart { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
        }
    }
}