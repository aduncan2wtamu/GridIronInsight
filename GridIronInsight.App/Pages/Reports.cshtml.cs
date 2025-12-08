using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using GridIronInsight.App.Models;

namespace GridIronInsight.App.Pages
{
    public class ReportsModel : PageModel
    {
        private readonly GridIronInsight.App.Models.GridIronContext _context;

        public ReportsModel(GridIronInsight.App.Models.GridIronContext context)
        {
            _context = context;
        }

        public IList<Team> Teams { get; set; } = default!;
        public IList<Player> Players { get; set; } = default!;
        public Dictionary<string, object> ReportData { get; set; } = new Dictionary<string, object>();

        public async Task OnGetAsync()
        {
            Teams = await _context.Teams
                .Include(t => t.Games)
                .Include(t => t.Players)
                .ToListAsync();

            Players = await _context.Players
                .Include(p => p.Team)
                .Include(p => p.GameStats)
                .OrderByDescending(p => p.GameStats.Sum(gs => gs.PassingYards + gs.RushingYards + gs.ReceivingYards))
                .Take(10)
                .ToListAsync();

            // Generate summary statistics
            ReportData["TotalGames"] = await _context.Games.CountAsync();
            ReportData["TotalPlayers"] = await _context.Players.CountAsync();
            ReportData["TotalTeams"] = await _context.Teams.CountAsync();
            ReportData["AverageScore"] = await _context.Games.AnyAsync() ? 
                await _context.Games.AverageAsync(g => g.TeamScore) : 0;
        }
    }
}