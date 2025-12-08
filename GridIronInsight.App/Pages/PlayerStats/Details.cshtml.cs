using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using GridIronInsight.App.Models;

namespace GridIronInsight.App.Pages.PlayerStats
{
    public class DetailsModel : PageModel
    {
        private readonly GridIronInsight.App.Models.GridIronContext _context;

        public DetailsModel(GridIronInsight.App.Models.GridIronContext context)
        {
            _context = context;
        }

        public Models.PlayerStats PlayerStats { get; set; } = default!;

        public async Task<IActionResult> OnGetAsync(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var playerstats = await _context.PlayerStats
                .Include(p => p.Player)
                .ThenInclude(p => p.Team)
                .FirstOrDefaultAsync(m => m.PlayerStatsId == id);
                
            if (playerstats == null)
            {
                return NotFound();
            }
            else
            {
                PlayerStats = playerstats;
            }
            return Page();
        }
    }
}