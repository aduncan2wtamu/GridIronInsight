using Microsoft.EntityFrameworkCore;

namespace GridIronInsight.App.Models
{
    public class GridIronContext : DbContext
    {
        public GridIronContext(DbContextOptions<GridIronContext> options)
            : base(options)
        {
        }

        public DbSet<Team> Teams { get; set; }
        public DbSet<Player> Players { get; set; }
        public DbSet<PlayerStats> PlayerStats { get; set; }
        public DbSet<Game> Games { get; set; }
        public DbSet<GamePlayerStats> GamePlayerStats { get; set; }
        public DbSet<Award> Awards { get; set; }
        public DbSet<Season> Seasons { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // Configure relationships
            modelBuilder.Entity<PlayerStats>()
                .HasOne(ps => ps.Player)
                .WithMany(p => p.Stats)
                .HasForeignKey(ps => ps.PlayerId);

            modelBuilder.Entity<Game>()
                .HasOne(g => g.Team)
                .WithMany(t => t.Games)
                .HasForeignKey(g => g.TeamId);

            modelBuilder.Entity<GamePlayerStats>()
                .HasOne(gps => gps.Game)
                .WithMany(g => g.GamePlayerStats)
                .HasForeignKey(gps => gps.GameId);

            modelBuilder.Entity<GamePlayerStats>()
                .HasOne(gps => gps.Player)
                .WithMany(p => p.GameStats)
                .HasForeignKey(gps => gps.PlayerId);

            modelBuilder.Entity<Award>()
                .HasOne(a => a.Player)
                .WithMany()
                .HasForeignKey(a => a.PlayerId);

            modelBuilder.Entity<Award>()
                .HasOne(a => a.Game)
                .WithMany()
                .HasForeignKey(a => a.GameId)
                .IsRequired(false);

            base.OnModelCreating(modelBuilder);
        }
    }
}
