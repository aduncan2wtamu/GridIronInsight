using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using GridIronInsight.App.Models;

namespace GridIronInsight.App.Pages.Games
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
            return Page();
        }

        [BindProperty]
        public Game Game { get; set; } = default!;

        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
            {
                ViewData["TeamId"] = new SelectList(await _context.Teams.ToListAsync(), "TeamId", "Name");
                return Page();
            }

            _context.Games.Add(Game);
            await _context.SaveChangesAsync();

            return RedirectToPage("./Index");
        }
    }
}