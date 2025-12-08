using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace GridIronInsight.App.Models
{
    public class Player
    {
        public int PlayerId { get; set; }

        [Required]
        [StringLength(100)]
        public string Name { get; set; }

        [Range(1, 99)]
        public int JerseyNumber { get; set; }

        [StringLength(20)]
        public string Position { get; set; }

        // Foreign key to Team
        [Display(Name = "Team")]
        public int TeamId { get; set; }

        // Navigation properties
        public Team Team { get; set; }
        public ICollection<PlayerStats> Stats { get; set; } = new List<PlayerStats>();
        public ICollection<GamePlayerStats> GameStats { get; set; } = new List<GamePlayerStats>();
    }
}
