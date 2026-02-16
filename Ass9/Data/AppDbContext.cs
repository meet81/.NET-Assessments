using Microsoft.EntityFrameworkCore;
using Ass9.Models;

namespace Ass9.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<Student> Students { get; set; }
    }
}
