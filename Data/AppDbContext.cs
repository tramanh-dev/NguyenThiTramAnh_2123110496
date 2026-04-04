using global::NguyenThiTramAnh_2123110496.Models;
using Microsoft.EntityFrameworkCore;

namespace NguyenThiTramAnh_2123110496.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<Product> Products { get; set; }
    }
}