using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using GridIronInsight.App.Models;

namespace GridIronInsight.App.Pages.PlayerStats
{
    public class IndexModel : PageModel
    {
        private readonly GridIronInsight.App.Models.GridIronContext _context;

        public IndexModel(GridIronInsight.App.Models.GridIronContext context)
        {
            _context = context;
        }

        public IList<Models.PlayerStats> PlayerStats { get; set; } = default!;
        public IList<Team> Teams { get; set; } = default!;
        public string? CurrentFilter { get; set; }
        public int? SelectedTeam { get; set; }

        public async Task OnGetAsync(string? searchString, int? teamFilter)
        {
            CurrentFilter = searchString;
            SelectedTeam = teamFilter;

            var query = _context.PlayerStats
                .Include(p => p.Player)
                .ThenInclude(p => p.Team)
                .AsQueryable();

            if (!string.IsNullOrEmpty(searchString))
            {
                query = query.Where(s => s.Player.Name.Contains(searchString) ||
                                        s.Player.Team.Name.Contains(searchString));
            }

            if (teamFilter.HasValue)
            {
                query = query.Where(s => s.Player.TeamId == teamFilter.Value);
            }

            PlayerStats = await query
                .OrderByDescending(p => p.PassingTouchdowns + p.RushingTouchdowns + p.ReceivingTouchdowns)
                .ThenByDescending(p => p.RushingYards + p.PassingYards + p.ReceivingYards)
                .ToListAsync();

            Teams = await _context.Teams
                .OrderBy(t => t.Name)
                .ToListAsync();
        }
    }
}