using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using GridIronInsight.App.Models;

namespace GridIronInsight.App.Pages
{
    public class AnalyticsModel : PageModel
    {
        private readonly GridIronInsight.App.Models.GridIronContext _context;

        public AnalyticsModel(GridIronInsight.App.Models.GridIronContext context)
        {
            _context = context;
        }

        public class PlayerPerformanceData
        {
            public string PlayerName { get; set; } = string.Empty;
            public string Position { get; set; } = string.Empty;
            public int TotalYards { get; set; }
            public int TotalTouchdowns { get; set; }
            public int GamesPlayed { get; set; }
            public double AverageYards => GamesPlayed > 0 ? (double)TotalYards / GamesPlayed : 0;
            public double AverageTouchdowns => GamesPlayed > 0 ? (double)TotalTouchdowns / GamesPlayed : 0;
        }

        public class TeamPerformanceData
        {
            public string TeamName { get; set; } = string.Empty;
            public int Wins { get; set; }
            public int Losses { get; set; }
            public int Ties { get; set; }
            public int TotalPoints { get; set; }
            public int TotalAllowed { get; set; }
            public double WinPercentage => (Wins + Losses + Ties) > 0 ? (double)Wins / (Wins + Losses + Ties) * 100 : 0;
        }

        public IList<PlayerPerformanceData> TopPerformers { get; set; } = new List<PlayerPerformanceData>();
        public IList<TeamPerformanceData> TeamStats { get; set; } = new List<TeamPerformanceData>();
        public Dictionary<string, int> PositionDistribution { get; set; } = new Dictionary<string, int>();
        public Dictionary<string, int> MonthlyGameCounts { get; set; } = new Dictionary<string, int>();

        public async Task OnGetAsync()
        {
            // Top Player Performers
            var gameStats = await _context.GamePlayerStats
                .Include(g => g.Player)
                .GroupBy(g => g.Player)
                .Select(g => new PlayerPerformanceData
                {
                    PlayerName = g.Key.Name,
                    Position = g.Key.Position,
                    TotalYards = g.Sum(s => s.PassingYards + s.RushingYards + s.ReceivingYards),
                    TotalTouchdowns = g.Sum(s => s.PassingTouchdowns + s.RushingTouchdowns + s.ReceivingTouchdowns),
                    GamesPlayed = g.Count()
                })
                .Where(p => p.GamesPlayed > 0)
                .OrderByDescending(p => p.TotalYards)
                .Take(10)
                .ToListAsync();

            TopPerformers = gameStats;

            // Team Performance Statistics
            var teams = await _context.Teams
                .Include(t => t.Games)
                .ToListAsync();

            TeamStats = teams.Select(t => new TeamPerformanceData
            {
                TeamName = t.Name,
                Wins = t.Games.Count(g => g.TeamScore > g.OpponentScore),
                Losses = t.Games.Count(g => g.TeamScore < g.OpponentScore),
                Ties = t.Games.Count(g => g.TeamScore == g.OpponentScore),
                TotalPoints = t.Games.Sum(g => g.TeamScore),
                TotalAllowed = t.Games.Sum(g => g.OpponentScore)
            }).ToList();

            // Position Distribution
            PositionDistribution = await _context.Players
                .Where(p => !string.IsNullOrEmpty(p.Position))
                .GroupBy(p => p.Position)
                .ToDictionaryAsync(g => g.Key, g => g.Count());

            // Monthly Game Distribution
            MonthlyGameCounts = await _context.Games
                .GroupBy(g => g.GameDate.ToString("yyyy-MM"))
                .ToDictionaryAsync(g => g.Key, g => g.Count());
        }
    }
}