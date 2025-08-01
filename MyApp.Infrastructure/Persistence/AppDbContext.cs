
using Microsoft.EntityFrameworkCore;
using MyApp.Domain;
using Npgsql.EntityFrameworkCore.PostgreSQL.Infrastructure.Internal;

namespace MyApp.Infrastructure.Persistence
{
    public class AppDbContext :DbContext
    {
        public DbSet<User> Users { get; set; }

        public AppDbContext(DbContextOptions<AppDbContext> options) :base(options)
        {

            
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
        }
    }
}
