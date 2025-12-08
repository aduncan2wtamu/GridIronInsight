using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using GridIronInsight.App.Models;

namespace GridIronInsight.App.Pages.Players
{
    public class IndexModel : PageModel
    {
        private readonly GridIronContext _context;

        public IndexModel(GridIronContext context)
        {
            _context = context;
        }

        public IList<Player> Players { get; set; } = default!;
        
        [BindProperty(SupportsGet = true)]
        public string SearchString { get; set; } = string.Empty;
        
        [BindProperty(SupportsGet = true)]
        public string PositionFilter { get; set; } = string.Empty;
        
        [BindProperty(SupportsGet = true)]
        public int? TeamFilter { get; set; }

        public SelectList Teams { get; set; } = default!;
        public SelectList Positions { get; set; } = default!;

        public async Task OnGetAsync()
        {
            var playersQuery = _context.Players.Include(p => p.Team).AsQueryable();

            if (!string.IsNullOrEmpty(SearchString))
            {
                playersQuery = playersQuery.Where(p => p.Name.Contains(SearchString));
            }

            if (!string.IsNullOrEmpty(PositionFilter))
            {
                playersQuery = playersQuery.Where(p => p.Position == PositionFilter);
            }

            if (TeamFilter.HasValue)
            {
                playersQuery = playersQuery.Where(p => p.TeamId == TeamFilter);
            }

            Players = await playersQuery.OrderBy(p => p.Name).ToListAsync();

            // Populate filter dropdowns
            var teams = await _context.Teams.ToListAsync();
            Teams = new SelectList(teams, "TeamId", "Name");

            var positions = new[] { "QB", "RB", "FB", "WR", "TE", "C", "G", "T", "DE", "DT", "NT", "OLB", "MLB", "ILB", "CB", "S", "K", "P" };
            Positions = new SelectList(positions);
        }
    }
}