using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using GridIronInsight.App.Models;

namespace GridIronInsight.App.Pages.Teams
{
    public class IndexModel : PageModel
    {
        private readonly GridIronContext _context;

        public IndexModel(GridIronContext context)
        {
            _context = context;
        }

        public IList<Team> Teams { get; set; } = default!;

        public async Task OnGetAsync()
        {
            Teams = await _context.Teams
                .Include(t => t.Players)
                .ToListAsync();
        }
    }
}