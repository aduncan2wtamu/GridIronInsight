using System.ComponentModel.DataAnnotations;

namespace GridIronInsight.App.Models
{
    public class Game
    {
        public int GameId { get; set; }

        [Required]
        public DateTime GameDate { get; set; }

        [Required]
        [StringLength(100)]
        public string Opponent { get; set; } = string.Empty;

        [StringLength(10)]
        public string HomeOrAway { get; set; } = "Home"; // Home or Away

        public int TeamScore { get; set; }
        public int OpponentScore { get; set; }

        [StringLength(10)]
        public string Result => TeamScore > OpponentScore ? "Win" : TeamScore < OpponentScore ? "Loss" : "Tie";

        [StringLength(200)]
        public string Notes { get; set; } = string.Empty;

        // Foreign key to Team
        public int TeamId { get; set; }

        // Navigation properties
        public Team Team { get; set; } = default!;
        public ICollection<GamePlayerStats> GamePlayerStats { get; set; } = new List<GamePlayerStats>();
    }
}