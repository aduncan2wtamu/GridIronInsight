using System.ComponentModel.DataAnnotations;

namespace GridIronInsight.App.Models
{
    public class GamePlayerStats
    {
        public int GamePlayerStatsId { get; set; }

        // Foreign keys
        public int GameId { get; set; }
        public int PlayerId { get; set; }

        // Offensive Stats
        public int PassingYards { get; set; }
        public int PassingTouchdowns { get; set; }
        public int Interceptions { get; set; }
        public int RushingYards { get; set; }
        public int RushingTouchdowns { get; set; }
        public int RushingAttempts { get; set; }
        public int ReceivingYards { get; set; }
        public int ReceivingTouchdowns { get; set; }
        public int Receptions { get; set; }

        // Defensive Stats
        public int Tackles { get; set; }
        public double Sacks { get; set; }
        public int ForcedFumbles { get; set; }
        public int Interceptions_Defense { get; set; }

        // Navigation properties
        public Game Game { get; set; } = default!;
        public Player Player { get; set; } = default!;
    }
}