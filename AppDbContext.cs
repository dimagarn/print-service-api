using Microsoft.EntityFrameworkCore;
using PrintServiceApi.Models;

namespace PrintServiceApi
{
    public class AppDbContext: DbContext
    {
        public DbSet<Order> Orders { get; set; }
        public DbSet<OrderFile> OrderFiles { get; set; }
        public DbSet<OrderItem> OrderItems { get; set; }
        public DbSet<Service> Services { get; set; }
        public DbSet<User> Users { get; set; }

        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
            
        }
    }
}
