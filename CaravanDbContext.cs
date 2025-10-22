using CaravanAPI.Models;
using Microsoft.EntityFrameworkCore;

namespace CaravanAPI
{
    public class CaravanDbContext : DbContext
    {
        public CaravanDbContext(DbContextOptions<CaravanDbContext> options)
        : base(options)
        {
        }

        public DbSet<Player> Players { get; set; }
        public DbSet<Rule> Rules { get; set; }
        public DbSet<Lobby> Lobbies { get; set; }
        public DbSet<RulesToLobbies> RulesToLobbies { get; set; }
    }
}
