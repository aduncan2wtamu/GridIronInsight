using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using GridIronInsight.App.Models;

namespace GridIronInsight.App.Pages
{
    public class DashboardModel : PageModel
    {
        private readonly GridIronContext _context;

        public DashboardModel(GridIronContext context)
        {
            _context = context;
        }

        public int TotalTeams { get; set; }
        public int TotalPlayers { get; set; }
        public int TotalGames { get; set; }
        public int Wins { get; set; }
        public int Losses { get; set; }
        public Dictionary<string, int> PlayersByPosition { get; set; } = new();
        public IList<Team> TeamsWithPlayerCounts { get; set; } = default!;
        public IList<Player> RecentPlayers { get; set; } = default!;
        public IList<Game> RecentGames { get; set; } = default!;

        public async Task OnGetAsync()
        {
            // Basic counts
            TotalTeams = await _context.Teams.CountAsync();
            TotalPlayers = await _context.Players.CountAsync();
            TotalGames = await _context.Games.CountAsync();
            Wins = await _context.Games.CountAsync(g => g.TeamScore > g.OpponentScore);
            Losses = await _context.Games.CountAsync(g => g.TeamScore < g.OpponentScore);

            // Players by position
            PlayersByPosition = await _context.Players
                .Where(p => !string.IsNullOrEmpty(p.Position))
                .GroupBy(p => p.Position)
                .Select(g => new { Position = g.Key, Count = g.Count() })
                .ToDictionaryAsync(x => x.Position, x => x.Count);

            // Teams with player counts
            TeamsWithPlayerCounts = await _context.Teams
                .Include(t => t.Players)
                .OrderByDescending(t => t.Players!.Count)
                .ToListAsync();

            // Recent players (last 5)
            RecentPlayers = await _context.Players
                .Include(p => p.Team)
                .OrderByDescending(p => p.PlayerId)
                .Take(5)
                .ToListAsync();

            // Recent games (last 5)
            RecentGames = await _context.Games
                .Include(g => g.Team)
                .OrderByDescending(g => g.GameDate)
                .Take(5)
                .ToListAsync();
        }
    }
}