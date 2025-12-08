using System.ComponentModel.DataAnnotations;

namespace GridIronInsight.App.Models
{
    public class Award
    {
        public int AwardId { get; set; }

        [Required]
        [StringLength(100)]
        public string Name { get; set; } = string.Empty;

        [StringLength(500)]
        public string Description { get; set; } = string.Empty;

        [Required]
        public DateTime AwardDate { get; set; }

        [Required]
        [StringLength(20)]
        public string AwardType { get; set; } = string.Empty; // MVP, Offensive Player, Defensive Player, etc.

        // Foreign keys
        public int PlayerId { get; set; }
        public int? GameId { get; set; } // Nullable for season awards

        // Calculated fields
        public double PerformanceScore { get; set; }
        public string Criteria { get; set; } = string.Empty;

        // Navigation properties
        public Player Player { get; set; } = default!;
        public Game? Game { get; set; }
    }

    public class Season
    {
        public int SeasonId { get; set; }

        [Required]
        public string Name { get; set; } = string.Empty; // e.g., "2024", "2024-2025"

        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }

        public bool IsActive { get; set; } = true;

        // Navigation properties
        public ICollection<Award> Awards { get; set; } = new List<Award>();
        public ICollection<Game> Games { get; set; } = new List<Game>();
    }
}