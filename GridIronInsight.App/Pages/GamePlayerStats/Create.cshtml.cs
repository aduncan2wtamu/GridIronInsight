using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using GridIronInsight.App.Models;

namespace GridIronInsight.App.Pages.GamePlayerStats
{
    public class CreateModel : PageModel
    {
        private readonly GridIronInsight.App.Models.GridIronContext _context;

        public CreateModel(GridIronInsight.App.Models.GridIronContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> OnGetAsync(int? gameId, int? playerId)
        {
            await LoadSelectLists();
            
            if (gameId.HasValue)
            {
                GamePlayerStats.GameId = gameId.Value;
            }
            if (playerId.HasValue)
            {
                GamePlayerStats.PlayerId = playerId.Value;
            }
            
            return Page();
        }

        [BindProperty]
        public Models.GamePlayerStats GamePlayerStats { get; set; } = default!;

        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
            {
                await LoadSelectLists();
                return Page();
            }

            _context.GamePlayerStats.Add(GamePlayerStats);
            await _context.SaveChangesAsync();

            return RedirectToPage("./Index");
        }
        
        private async Task LoadSelectLists()
        {
            ViewData["GameId"] = new SelectList(
                await _context.Games
                    .Include(g => g.Team)
                    .OrderByDescending(g => g.GameDate)
                    .Select(g => new { 
                        g.GameId, 
                        DisplayText = g.Team!.Name + " vs " + g.Opponent + " (" + g.GameDate.ToString("MM/dd/yyyy") + ")"
                    })
                    .ToListAsync(),
                "GameId", "DisplayText");
                
            ViewData["PlayerId"] = new SelectList(
                await _context.Players
                    .Include(p => p.Team)
                    .OrderBy(p => p.Team!.Name)
                    .ThenBy(p => p.Name)
                    .Select(p => new {
                        p.PlayerId,
                        DisplayText = p.Name + " (#" + p.JerseyNumber + ") - " + p.Team!.Name
                    })
                    .ToListAsync(),
                "PlayerId", "DisplayText");
        }
    }
}