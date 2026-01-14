using Microsoft.EntityFrameworkCore;
using SIM_3_MPA_101.Models;

namespace SIM_3_MPA_101.Contexts
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions options) : base(options)
        {
        }
        public DbSet<Architect> Architects { get; set; }
        public DbSet<Position> Positions { get; set; }
    }
}
