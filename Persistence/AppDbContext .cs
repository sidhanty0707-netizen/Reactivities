using Domain;
using Microsoft.EntityFrameworkCore;

namespace Persistence
{
    public class AppDbContextp : DbContext
    {
        public AppDbContextp(DbContextOptions<AppDbContextp> options) : base(options)
        {
        }

        public DbSet<Activity> Activities { get; set; }
    }
}
