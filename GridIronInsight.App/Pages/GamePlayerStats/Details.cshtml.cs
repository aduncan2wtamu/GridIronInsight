using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using GridIronInsight.App.Models;

namespace GridIronInsight.App.Pages.GamePlayerStats
{
    public class DetailsModel : PageModel
    {
        private readonly GridIronInsight.App.Models.GridIronContext _context;

        public DetailsModel(GridIronInsight.App.Models.GridIronContext context)
        {
            _context = context;
        }

        public Models.GamePlayerStats GamePlayerStats { get; set; } = default!;

        public async Task<IActionResult> OnGetAsync(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var gameplayerstats = await _context.GamePlayerStats
                .Include(g => g.Game)
                .ThenInclude(g => g.Team)
                .Include(g => g.Player)
                .ThenInclude(p => p.Team)
                .FirstOrDefaultAsync(m => m.GamePlayerStatsId == id);
                
            if (gameplayerstats == null)
            {
                return NotFound();
            }
            else
            {
                GamePlayerStats = gameplayerstats;
            }
            return Page();
        }
    }
}