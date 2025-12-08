using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using GridIronInsight.App.Models;

namespace GridIronInsight.App.Pages.Players
{
    public class CreateModel : PageModel
    {
        private readonly GridIronContext _context;

        public CreateModel(GridIronContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> OnGetAsync()
        {
            ViewData["TeamId"] = new SelectList(await _context.Teams.ToListAsync(), "TeamId", "Name");
            ViewData["Positions"] = new SelectList(new[] {
                "QB", "RB", "FB", "WR", "TE", "C", "G", "T",
                "DE", "DT", "NT", "OLB", "MLB", "ILB", "CB", "S", "K", "P"
            });
            return Page();
        }

        [BindProperty]
        public Player Player { get; set; } = default!;

        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
            {
                ViewData["TeamId"] = new SelectList(await _context.Teams.ToListAsync(), "TeamId", "Name");
                ViewData["Positions"] = new SelectList(new[] {
                    "QB", "RB", "FB", "WR", "TE", "C", "G", "T",
                    "DE", "DT", "NT", "OLB", "MLB", "ILB", "CB", "S", "K", "P"
                });
                return Page();
            }

            _context.Players.Add(Player);
            await _context.SaveChangesAsync();

            return RedirectToPage("./Index");
        }
    }
}