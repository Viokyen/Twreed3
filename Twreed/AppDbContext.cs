using Microsoft.EntityFrameworkCore;
using System.Threading;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory.Database;

namespace Twreed
{
    public class User
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
    }

    public class Product
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public decimal Price { get; set; }
    }

    public class AppDbContext : DbContext
    {
        public DbSet<User> Users { get; set; }
        public DbSet<Product> Products { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer(
    "Server=tcp:twreed-sql-server1.database.windows.net,1433;" +
    "Initial Catalog=Tenders;" +
    "Encrypt=True;TrustServerCertificate=False;Connection Timeout=60;" +
    "Authentication=Active Directory Interactive;" +
    "User ID=omar.alhozimi@outlook.com;"
);




        }
    }
}