using BlogWebAPI.Model;
using Microsoft.EntityFrameworkCore;

namespace BlogWebAPI.DatabaseContext
{
    public class DataBaseContext : DbContext
    {
        public DataBaseContext(DbContextOptions<DataBaseContext> options) : base(options) { }

        public DbSet<Posts> posts { get; set; }
        public DbSet<Category> Category { get; set; }

        public DbSet<User> users { get; set; }
    }
}
