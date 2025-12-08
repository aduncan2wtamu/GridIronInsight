using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using GridIronInsight.App.Models;

namespace GridIronInsight.App.Pages.Players
{
    public class EditModel : PageModel
    {
        private readonly GridIronContext _context;

        public EditModel(GridIronContext context)
        {
            _context = context;
        }

        [BindProperty]
        public Player Player { get; set; } = default!;

        public async Task<IActionResult> OnGetAsync(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var player = await _context.Players.FirstOrDefaultAsync(m => m.PlayerId == id);
            if (player == null)
            {
                return NotFound();
            }
            Player = player;
            ViewData["TeamId"] = new SelectList(await _context.Teams.ToListAsync(), "TeamId", "Name");
            ViewData["Positions"] = new SelectList(new[] {
                "QB", "RB", "FB", "WR", "TE", "C", "G", "T",
                "DE", "DT", "NT", "OLB", "MLB", "ILB", "CB", "S", "K", "P"
            });
            return Page();
        }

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

            _context.Attach(Player).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!PlayerExists(Player.PlayerId))
                {
                    return NotFound();
                }
                else
                {
                    throw;
                }
            }

            return RedirectToPage("./Index");
        }

        private bool PlayerExists(int id)
        {
            return _context.Players.Any(e => e.PlayerId == id);
        }
    }
}