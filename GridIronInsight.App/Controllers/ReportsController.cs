using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using GridIronInsight.App.Models;
using System.Text.Json;
using System.Text;

namespace GridIronInsight.App.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ReportsController : ControllerBase
    {
        private readonly GridIronContext _context;

        public ReportsController(GridIronContext context)
        {
            _context = context;
        }

        [HttpGet("team/{teamId}/season-summary")]
        public async Task<IActionResult> GetTeamSeasonSummary(int teamId)
        {
            var team = await _context.Teams
                .Include(t => t.Games)
                .Include(t => t.Players)
                .ThenInclude(p => p.GameStats)
                .FirstOrDefaultAsync(t => t.TeamId == teamId);

            if (team == null) return NotFound();

            var summary = new
            {
                TeamInfo = new { team.Name, team.City, team.Coach },
                Record = new
                {
                    Wins = team.Games.Count(g => g.TeamScore > g.OpponentScore),
                    Losses = team.Games.Count(g => g.TeamScore < g.OpponentScore),
                    Ties = team.Games.Count(g => g.TeamScore == g.OpponentScore)
                },
                Scoring = new
                {
                    TotalPointsFor = team.Games.Sum(g => g.TeamScore),
                    TotalPointsAgainst = team.Games.Sum(g => g.OpponentScore),
                    AveragePointsFor = team.Games.Any() ? team.Games.Average(g => g.TeamScore) : 0,
                    AveragePointsAgainst = team.Games.Any() ? team.Games.Average(g => g.OpponentScore) : 0
                },
                TopPerformers = team.Players.Select(p => new
                {
                    p.Name,
                    p.Position,
                    TotalYards = p.GameStats.Sum(gs => gs.PassingYards + gs.RushingYards + gs.ReceivingYards),
                    TotalTouchdowns = p.GameStats.Sum(gs => gs.PassingTouchdowns + gs.RushingTouchdowns + gs.ReceivingTouchdowns),
                    GamesPlayed = p.GameStats.Count()
                }).OrderByDescending(p => p.TotalYards).Take(5)
            };

            return Ok(summary);
        }

        [HttpGet("player/{playerId}/performance-report")]
        public async Task<IActionResult> GetPlayerPerformanceReport(int playerId)
        {
            var player = await _context.Players
                .Include(p => p.Team)
                .Include(p => p.GameStats)
                .ThenInclude(gs => gs.Game)
                .FirstOrDefaultAsync(p => p.PlayerId == playerId);

            if (player == null) return NotFound();

            var report = new
            {
                PlayerInfo = new { player.Name, player.Position, player.JerseyNumber, TeamName = player.Team?.Name },
                CareerStats = new
                {
                    GamesPlayed = player.GameStats.Count(),
                    TotalYards = player.GameStats.Sum(gs => gs.PassingYards + gs.RushingYards + gs.ReceivingYards),
                    TotalTouchdowns = player.GameStats.Sum(gs => gs.PassingTouchdowns + gs.RushingTouchdowns + gs.ReceivingTouchdowns),
                    AverageYards = player.GameStats.Any() ? player.GameStats.Average(gs => gs.PassingYards + gs.RushingYards + gs.ReceivingYards) : 0,
                    AverageTouchdowns = player.GameStats.Any() ? player.GameStats.Average(gs => gs.PassingTouchdowns + gs.RushingTouchdowns + gs.ReceivingTouchdowns) : 0
                },
                GameByGamePerformance = player.GameStats.OrderByDescending(gs => gs.Game.GameDate).Select(gs => new
                {
                    GameDate = gs.Game.GameDate,
                    Opponent = gs.Game.Opponent,
                    Result = gs.Game.Result,
                    TotalYards = gs.PassingYards + gs.RushingYards + gs.ReceivingYards,
                    TotalTouchdowns = gs.PassingTouchdowns + gs.RushingTouchdowns + gs.ReceivingTouchdowns,
                    Tackles = gs.Tackles
                })
            };

            return Ok(report);
        }

        [HttpGet("export/csv/teams")]
        public async Task<IActionResult> ExportTeamsToCSV()
        {
            var teams = await _context.Teams
                .Include(t => t.Games)
                .Include(t => t.Players)
                .ToListAsync();

            var csv = new StringBuilder();
            csv.AppendLine("Team Name,City,Coach,Games Played,Wins,Losses,Ties,Total Points For,Total Points Against,Win Percentage");

            foreach (var team in teams)
            {
                var wins = team.Games.Count(g => g.TeamScore > g.OpponentScore);
                var losses = team.Games.Count(g => g.TeamScore < g.OpponentScore);
                var ties = team.Games.Count(g => g.TeamScore == g.OpponentScore);
                var totalGames = wins + losses + ties;
                var winPct = totalGames > 0 ? (double)wins / totalGames * 100 : 0;

                csv.AppendLine($"{team.Name},{team.City},{team.Coach},{totalGames},{wins},{losses},{ties},{team.Games.Sum(g => g.TeamScore)},{team.Games.Sum(g => g.OpponentScore)},{winPct:F1}%");
            }

            var bytes = Encoding.UTF8.GetBytes(csv.ToString());
            return File(bytes, "text/csv", "teams_report.csv");
        }

        [HttpGet("mvp-calculator")]
        public async Task<IActionResult> CalculateMVPCandidates()
        {
            var players = await _context.Players
                .Include(p => p.Team)
                .Include(p => p.GameStats)
                .ToListAsync();

            var mvpCandidates = players.Select(p => new
            {
                p.PlayerId,
                p.Name,
                p.Position,
                TeamName = p.Team?.Name,
                GamesPlayed = p.GameStats.Count(),
                TotalYards = p.GameStats.Sum(gs => gs.PassingYards + gs.RushingYards + gs.ReceivingYards),
                TotalTouchdowns = p.GameStats.Sum(gs => gs.PassingTouchdowns + gs.RushingTouchdowns + gs.ReceivingTouchdowns),
                TotalTackles = p.GameStats.Sum(gs => gs.Tackles),
                MVPScore = CalculateMVPScore(p.GameStats.ToList())
            })
            .Where(p => p.GamesPlayed >= 3) // Minimum games requirement
            .OrderByDescending(p => p.MVPScore)
            .Take(10);

            return Ok(mvpCandidates);
        }

        private double CalculateMVPScore(List<Models.GamePlayerStats> gameStats)
        {
            if (!gameStats.Any()) return 0;

            var totalYards = gameStats.Sum(gs => gs.PassingYards + gs.RushingYards + gs.ReceivingYards);
            var totalTouchdowns = gameStats.Sum(gs => gs.PassingTouchdowns + gs.RushingTouchdowns + gs.ReceivingTouchdowns);
            var totalTackles = gameStats.Sum(gs => gs.Tackles);
            var gamesPlayed = gameStats.Count();

            // MVP Formula: (Yards * 0.1) + (TDs * 6) + (Tackles * 1) + consistency bonus
            var baseScore = (totalYards * 0.1) + (totalTouchdowns * 6) + totalTackles;
            var avgPerGame = baseScore / gamesPlayed;
            
            // Consistency bonus - reward players who perform well consistently
            var gameScores = gameStats.Select(gs => (gs.PassingYards + gs.RushingYards + gs.ReceivingYards) * 0.1 + 
                                                   (gs.PassingTouchdowns + gs.RushingTouchdowns + gs.ReceivingTouchdowns) * 6 + 
                                                   gs.Tackles).ToList();
            var variance = gameScores.Any() ? gameScores.Select(score => Math.Pow(score - avgPerGame, 2)).Average() : 0;
            var consistencyBonus = Math.Max(0, 10 - Math.Sqrt(variance));

            return avgPerGame + consistencyBonus;
        }
    }
}