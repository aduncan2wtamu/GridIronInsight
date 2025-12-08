using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using GridIronInsight.App.Models;

namespace GridIronInsight.App.Pages.PlayerStats
{
    public class CreateModel : PageModel
    {
        private readonly GridIronInsight.App.Models.GridIronContext _context;

        public CreateModel(GridIronInsight.App.Models.GridIronContext context)
        {
            _context = context;
        }

        public IActionResult OnGet()
        {
            ViewData["PlayerId"] = new SelectList(_context.Players, "PlayerId", "Name");
            return Page();
        }

        [BindProperty]
        public Models.PlayerStats PlayerStats { get; set; } = default!;

        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
            {
                ViewData["PlayerId"] = new SelectList(_context.Players, "PlayerId", "Name");
                return Page();
            }

            _context.PlayerStats.Add(PlayerStats);
            await _context.SaveChangesAsync();

            return RedirectToPage("./Index");
        }
    }
}