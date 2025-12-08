using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using GridIronInsight.App.Models;

namespace GridIronInsight.App.Pages.Awards
{
    public class IndexModel : PageModel
    {
        private readonly GridIronInsight.App.Models.GridIronContext _context;

        public IndexModel(GridIronInsight.App.Models.GridIronContext context)
        {
            _context = context;
        }

        public IList<Award> Awards { get; set; } = default!;
        public string? CurrentFilter { get; set; }
        public string? AwardTypeFilter { get; set; }

        public async Task OnGetAsync(string? searchString, string? awardType)
        {
            CurrentFilter = searchString;
            AwardTypeFilter = awardType;

            var query = _context.Awards
                .Include(a => a.Player)
                .ThenInclude(p => p.Team)
                .Include(a => a.Game)
                .AsQueryable();

            if (!string.IsNullOrEmpty(searchString))
            {
                query = query.Where(a => a.Player.Name.Contains(searchString) ||
                                        a.Name.Contains(searchString));
            }

            if (!string.IsNullOrEmpty(awardType))
            {
                query = query.Where(a => a.AwardType == awardType);
            }

            Awards = await query
                .OrderByDescending(a => a.AwardDate)
                .ThenByDescending(a => a.PerformanceScore)
                .ToListAsync();
        }

        public async Task<IActionResult> OnPostGenerateWeeklyAwardsAsync()
        {
            var lastWeekStart = DateTime.Now.AddDays(-7);
            var gameStats = await _context.GamePlayerStats
                .Include(gs => gs.Player)
                .Include(gs => gs.Game)
                .Where(gs => gs.Game.GameDate >= lastWeekStart)
                .ToListAsync();

            if (!gameStats.Any())
            {
                TempData["Message"] = "No games found in the last week.";
                return RedirectToPage();
            }

            var awards = new List<Award>();

            // Weekly MVP (best overall performance)
            var mvp = gameStats
                .GroupBy(gs => gs.PlayerId)
                .Select(g => new { 
                    PlayerId = g.Key, 
                    Score = g.Sum(gs => (gs.PassingYards + gs.RushingYards + gs.ReceivingYards) * 0.1 + 
                                       (gs.PassingTouchdowns + gs.RushingTouchdowns + gs.ReceivingTouchdowns) * 6 + 
                                       gs.Tackles)
                })
                .OrderByDescending(p => p.Score)
                .FirstOrDefault();

            if (mvp != null)
            {
                awards.Add(new Award
                {
                    Name = "Weekly MVP",
                    Description = "Best overall performance in the past week",
                    AwardDate = DateTime.Now,
                    AwardType = "MVP",
                    PlayerId = mvp.PlayerId,
                    PerformanceScore = mvp.Score,
                    Criteria = "Highest combined offensive and defensive performance score"
                });
            }

            // Offensive Player of the Week
            var offensivePlayer = gameStats
                .GroupBy(gs => gs.PlayerId)
                .Select(g => new {
                    PlayerId = g.Key,
                    Yards = g.Sum(gs => gs.PassingYards + gs.RushingYards + gs.ReceivingYards),
                    TDs = g.Sum(gs => gs.PassingTouchdowns + gs.RushingTouchdowns + gs.ReceivingTouchdowns)
                })
                .OrderByDescending(p => p.Yards + (p.TDs * 10))
                .FirstOrDefault();

            if (offensivePlayer != null)
            {
                awards.Add(new Award
                {
                    Name = "Offensive Player of the Week",
                    Description = "Best offensive performance in the past week",
                    AwardDate = DateTime.Now,
                    AwardType = "Offensive",
                    PlayerId = offensivePlayer.PlayerId,
                    PerformanceScore = offensivePlayer.Yards + (offensivePlayer.TDs * 10),
                    Criteria = $"{offensivePlayer.Yards} total yards, {offensivePlayer.TDs} touchdowns"
                });
            }

            // Defensive Player of the Week
            var defensivePlayer = gameStats
                .GroupBy(gs => gs.PlayerId)
                .Select(g => new {
                    PlayerId = g.Key,
                    DefensiveScore = g.Sum(gs => gs.Tackles + (gs.Sacks * 2) + (gs.ForcedFumbles * 3) + (gs.Interceptions_Defense * 3))
                })
                .Where(p => p.DefensiveScore > 0)
                .OrderByDescending(p => p.DefensiveScore)
                .FirstOrDefault();

            if (defensivePlayer != null)
            {
                awards.Add(new Award
                {
                    Name = "Defensive Player of the Week",
                    Description = "Best defensive performance in the past week",
                    AwardDate = DateTime.Now,
                    AwardType = "Defensive",
                    PlayerId = defensivePlayer.PlayerId,
                    PerformanceScore = defensivePlayer.DefensiveScore,
                    Criteria = "Highest defensive impact score"
                });
            }

            foreach (var award in awards)
            {
                _context.Awards.Add(award);
            }

            await _context.SaveChangesAsync();
            TempData["Message"] = $"Generated {awards.Count} weekly awards successfully!";
            
            return RedirectToPage();
        }
    }
}