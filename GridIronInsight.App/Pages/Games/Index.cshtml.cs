using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using GridIronInsight.App.Models;

namespace GridIronInsight.App.Pages.Games
{
    public class IndexModel : PageModel
    {
        private readonly GridIronContext _context;

        public IndexModel(GridIronContext context)
        {
            _context = context;
        }

        public IList<Game> Games { get; set; } = default!;

        public async Task OnGetAsync()
        {
            Games = await _context.Games
                .Include(g => g.Team)
                .OrderByDescending(g => g.GameDate)
                .ToListAsync();
        }
    }
}