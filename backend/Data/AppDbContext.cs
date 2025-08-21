using Microsoft.EntityFrameworkCore;
using TaskApi.Models;

namespace TaskApi.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<User> Users { get; set; }
        public DbSet<TaskJob> Tasks { get; set; }
    }

    public class DbContext
    {
    }

    public class DbContextOptions<T>
    {
    }

    public class DbSet<T>
    {
    }
}
