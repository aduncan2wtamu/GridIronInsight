using System.ComponentModel.DataAnnotations;

namespace GridIronInsight.App.Models
{
    public class PlayerStats
    {
        public int PlayerStatsId { get; set; }

        // Foreign key to Player
        public int PlayerId { get; set; }

        [Required]
        public string Season { get; set; } = string.Empty;

        // Offensive Stats
        public int PassingYards { get; set; }
        public int PassingTouchdowns { get; set; }
        public int Interceptions { get; set; }
        public int RushingYards { get; set; }
        public int RushingTouchdowns { get; set; }
        public int ReceivingYards { get; set; }
        public int ReceivingTouchdowns { get; set; }
        public int Receptions { get; set; }

        // Defensive Stats
        public int Tackles { get; set; }
        public int Sacks { get; set; }
        public int ForcedFumbles { get; set; }
        public int Interceptions_Defense { get; set; }

        // Special Teams
        public int FieldGoalsMade { get; set; }
        public int FieldGoalsAttempted { get; set; }
        public int ExtraPointsMade { get; set; }
        public int ExtraPointsAttempted { get; set; }

        // Navigation property
        public Player Player { get; set; } = default!;
    }
}