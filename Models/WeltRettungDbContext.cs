using Microsoft.EntityFrameworkCore;

namespace WeltRettung.Models;

public class WeltRettungDbContext : DbContext
{
    public DbSet<Aggressor> Aggressors { get; set; }
    public DbSet<Bedrohung> Bedrohungs { get; set; }
    public DbSet<Held> Helds { get; set; }
    public WeltRettungDbContext(DbContextOptions<WeltRettungDbContext> opts) : base(opts)
    {
        
    }
}