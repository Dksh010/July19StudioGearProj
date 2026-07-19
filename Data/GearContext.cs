using July17.Models;
using Microsoft.EntityFrameworkCore;

namespace July17.Data
{
    public class GearContext : DbContext
    {
        public GearContext(DbContextOptions<GearContext> options) : base( options )
        {
        }
        public DbSet<StudioGear> Gears { get; set; }
    }
}
