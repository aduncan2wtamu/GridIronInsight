using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace GridIronInsight.App.Models
{
    public class Team
    {
        public int TeamId { get; set; }

        [Required]
        [StringLength(100)]
        public string Name { get; set; }

        [StringLength(50)]
        public string City { get; set; }

        [StringLength(50)]
        public string Coach { get; set; }

        // Navigation properties: one team has many players and games
        public ICollection<Player> Players { get; set; } = new List<Player>();
        public ICollection<Game> Games { get; set; } = new List<Game>();
    }
}
