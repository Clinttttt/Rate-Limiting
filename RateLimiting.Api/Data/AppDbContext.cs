using Microsoft.EntityFrameworkCore;
using RateLimiting.Api.Entity;

namespace RateLimiting.Api.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions options) : base(options)
        {
        }


       public DbSet<Human> Humans { get; set; }
    }
}
