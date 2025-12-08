using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using GridIronInsight.App.Models;

namespace GridIronInsight.App.Pages.GamePlayerStats
{
    public class IndexModel : PageModel
    {
        private readonly GridIronInsight.App.Models.GridIronContext _context;

        public IndexModel(GridIronInsight.App.Models.GridIronContext context)
        {
            _context = context;
        }

        public IList<Models.GamePlayerStats> GamePlayerStats { get; set; } = default!;
        public IList<Team> Teams { get; set; } = default!;
        public IList<Game> Games { get; set; } = default!;
        public string? CurrentFilter { get; set; }
        public int? SelectedTeam { get; set; }
        public int? SelectedGame { get; set; }

        public async Task OnGetAsync(string? searchString, int? teamFilter, int? gameFilter)
        {
            CurrentFilter = searchString;
            SelectedTeam = teamFilter;
            SelectedGame = gameFilter;

            var query = _context.GamePlayerStats
                .Include(g => g.Player)
                .ThenInclude(p => p.Team)
                .Include(g => g.Game)
                .ThenInclude(g => g.Team)
                .AsQueryable();

            if (!string.IsNullOrEmpty(searchString))
            {
                query = query.Where(s => s.Player.Name.Contains(searchString) ||
                                        s.Game.Opponent.Contains(searchString));
            }

            if (teamFilter.HasValue)
            {
                query = query.Where(s => s.Player.TeamId == teamFilter.Value);
            }

            if (gameFilter.HasValue)
            {
                query = query.Where(s => s.GameId == gameFilter.Value);
            }

            GamePlayerStats = await query
                .OrderByDescending(g => g.Game.GameDate)
                .ThenBy(g => g.Player.Name)
                .ToListAsync();

            Teams = await _context.Teams.OrderBy(t => t.Name).ToListAsync();
            Games = await _context.Games
                .Include(g => g.Team)
                .OrderByDescending(g => g.GameDate)
                .Take(20)
                .ToListAsync();
        }
    }
}