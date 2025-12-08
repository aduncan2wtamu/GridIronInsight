using GridIronInsight.App.Models;

namespace GridIronInsight.App.Data
{
    public static class DbInitializer
    {
        public static void Initialize(GridIronContext context)
        {
            context.Database.EnsureCreated();

            // Look for any teams
            if (context.Teams.Any())
            {
                return; // DB has been seeded
            }

            var teams = new Team[]
            {
                new Team { Name = "Dallas Cowboys", City = "Dallas", Coach = "Brian Scottenheimer" },
                new Team { Name = "New England Patriots", City = "Foxborough", Coach = "Mike Vrabel" },
                new Team { Name = "Green Bay Packers", City = "Green Bay", Coach = "Matt LaFleur" },
                new Team { Name = "Kansas City Chiefs", City = "Kansas City", Coach = "Andy Reid" }
            };

            foreach (Team team in teams)
            {
                context.Teams.Add(team);
            }
            context.SaveChanges();

            var players = new Player[]
            {
                // Cowboys
                new Player { Name = "Dak Prescott", JerseyNumber = 4, Position = "QB", TeamId = 1 },
                new Player { Name = "George Pickens", JerseyNumber = 21, Position = "WR ", TeamId = 1 },
                new Player { Name = "CeeDee Lamb", JerseyNumber = 88, Position = "WR", TeamId = 1 },
                
                // Patriots  
                new Player { Name = "Drake Maye", JerseyNumber = 10, Position = "QB", TeamId = 2 },
                new Player { Name = "Rhamondre Stevenson", JerseyNumber = 38, Position = "RB", TeamId = 2 },
                new Player { Name = "DeVante Parker", JerseyNumber = 1, Position = "WR", TeamId = 2 },
                
                // Packers
                new Player { Name = "Jordan Love", JerseyNumber = 12, Position = "QB", TeamId = 3 },
                new Player { Name = "Aaron Jones", JerseyNumber = 33, Position = "RB", TeamId = 3 },
                new Player { Name = "Davante Adams", JerseyNumber = 17, Position = "WR", TeamId = 3 },
                
                // Chiefs
                new Player { Name = "Patrick Mahomes", JerseyNumber = 15, Position = "QB", TeamId = 4 },
                new Player { Name = "Xavier Worthy", JerseyNumber = 25, Position = "RB", TeamId = 4 },
                new Player { Name = "Rashee Rice", JerseyNumber = 10, Position = "WR", TeamId = 4 }
            };

            foreach (Player player in players)
            {
                context.Players.Add(player);
            }
            context.SaveChanges();

            // Look for any games
            if (context.Games.Any())
            {
                return; // Games already seeded
            }

            var games = new Game[]
            {
                // Cowboys games
                new Game 
                { 
                    TeamId = 1, 
                    GameDate = DateTime.Now.AddDays(-30), 
                    Opponent = "Philadelphia Eagles", 
                    HomeOrAway = "Home", 
                    TeamScore = 24, 
                    OpponentScore = 17,
                    Notes = "Great defensive performance in the 4th quarter"
                },
                new Game 
                { 
                    TeamId = 1, 
                    GameDate = DateTime.Now.AddDays(-23), 
                    Opponent = "New York Giants", 
                    HomeOrAway = "Away", 
                    TeamScore = 21, 
                    OpponentScore = 28,
                    Notes = "Tough loss on the road, missed field goal in overtime"
                },
                
                // Patriots games
                new Game 
                { 
                    TeamId = 2, 
                    GameDate = DateTime.Now.AddDays(-28), 
                    Opponent = "Buffalo Bills", 
                    HomeOrAway = "Home", 
                    TeamScore = 14, 
                    OpponentScore = 31,
                    Notes = "Struggled on offense, need to improve running game"
                },
                new Game 
                { 
                    TeamId = 2, 
                    GameDate = DateTime.Now.AddDays(-21), 
                    Opponent = "Miami Dolphins", 
                    HomeOrAway = "Away", 
                    TeamScore = 27, 
                    OpponentScore = 24,
                    Notes = "Comeback victory! Mac Jones threw for 300+ yards"
                },
                
                // Packers games
                new Game 
                { 
                    TeamId = 3, 
                    GameDate = DateTime.Now.AddDays(-25), 
                    Opponent = "Chicago Bears", 
                    HomeOrAway = "Home", 
                    TeamScore = 35, 
                    OpponentScore = 10,
                    Notes = "Dominant performance, Aaron Rodgers 4 TD passes"
                },
                new Game 
                { 
                    TeamId = 3, 
                    GameDate = DateTime.Now.AddDays(-18), 
                    Opponent = "Detroit Lions", 
                    HomeOrAway = "Away", 
                    TeamScore = 28, 
                    OpponentScore = 28,
                    Notes = "Exciting tie game, went to overtime"
                },
                
                // Chiefs games
                new Game 
                { 
                    TeamId = 4, 
                    GameDate = DateTime.Now.AddDays(-26), 
                    Opponent = "Las Vegas Raiders", 
                    HomeOrAway = "Home", 
                    TeamScore = 42, 
                    OpponentScore = 21,
                    Notes = "Mahomes magic! 5 touchdown passes in victory"
                },
                new Game 
                { 
                    TeamId = 4, 
                    GameDate = DateTime.Now.AddDays(-19), 
                    Opponent = "Denver Broncos", 
                    HomeOrAway = "Away", 
                    TeamScore = 31, 
                    OpponentScore = 17,
                    Notes = "Strong road win, defense forced 3 turnovers"
                }
            };

            foreach (Game game in games)
            {
                context.Games.Add(game);
            }
            context.SaveChanges();

            // Add sample game player statistics
            if (context.GamePlayerStats.Any())
            {
                return; // GamePlayerStats already seeded
            }

            var gamePlayerStats = new GamePlayerStats[]
            {
                // Cowboys vs Giants game stats
                new GamePlayerStats
                {
                    GameId = 1, PlayerId = 1, // Tom Brady
                    PassingYards = 285, PassingTouchdowns = 2, Interceptions = 1,
                    RushingYards = 5, RushingTouchdowns = 0, RushingAttempts = 3,
                    ReceivingYards = 0, ReceivingTouchdowns = 0, Receptions = 0,
                    Tackles = 0, Sacks = 0, ForcedFumbles = 0, Interceptions_Defense = 0
                },
                new GamePlayerStats
                {
                    GameId = 1, PlayerId = 2, // Ezekiel Elliott
                    PassingYards = 0, PassingTouchdowns = 0, Interceptions = 0,
                    RushingYards = 95, RushingTouchdowns = 1, RushingAttempts = 22,
                    ReceivingYards = 35, ReceivingTouchdowns = 0, Receptions = 4,
                    Tackles = 0, Sacks = 0, ForcedFumbles = 0, Interceptions_Defense = 0
                },
                new GamePlayerStats
                {
                    GameId = 1, PlayerId = 3, // Mike Evans
                    PassingYards = 0, PassingTouchdowns = 0, Interceptions = 0,
                    RushingYards = 0, RushingTouchdowns = 0, RushingAttempts = 0,
                    ReceivingYards = 125, ReceivingTouchdowns = 1, Receptions = 8,
                    Tackles = 0, Sacks = 0, ForcedFumbles = 0, Interceptions_Defense = 0
                },

                // Patriots vs Bills game stats
                new GamePlayerStats
                {
                    GameId = 2, PlayerId = 4, // Aaron Rodgers
                    PassingYards = 195, PassingTouchdowns = 1, Interceptions = 2,
                    RushingYards = 12, RushingTouchdowns = 0, RushingAttempts = 4,
                    ReceivingYards = 0, ReceivingTouchdowns = 0, Receptions = 0,
                    Tackles = 0, Sacks = 0, ForcedFumbles = 0, Interceptions_Defense = 0
                },
                new GamePlayerStats
                {
                    GameId = 2, PlayerId = 5, // Saquon Barkley
                    PassingYards = 0, PassingTouchdowns = 0, Interceptions = 0,
                    RushingYards = 72, RushingTouchdowns = 0, RushingAttempts = 18,
                    ReceivingYards = 28, ReceivingTouchdowns = 0, Receptions = 3,
                    Tackles = 0, Sacks = 0, ForcedFumbles = 0, Interceptions_Defense = 0
                },
                new GamePlayerStats
                {
                    GameId = 2, PlayerId = 6, // Julio Jones
                    PassingYards = 0, PassingTouchdowns = 0, Interceptions = 0,
                    RushingYards = 0, RushingTouchdowns = 0, RushingAttempts = 0,
                    ReceivingYards = 88, ReceivingTouchdowns = 1, Receptions = 6,
                    Tackles = 0, Sacks = 0, ForcedFumbles = 0, Interceptions_Defense = 0
                },

                // Add some defensive stats for linebackers
                new GamePlayerStats
                {
                    GameId = 1, PlayerId = 7, // Khalil Mack
                    PassingYards = 0, PassingTouchdowns = 0, Interceptions = 0,
                    RushingYards = 0, RushingTouchdowns = 0, RushingAttempts = 0,
                    ReceivingYards = 0, ReceivingTouchdowns = 0, Receptions = 0,
                    Tackles = 8, Sacks = 1.5, ForcedFumbles = 1, Interceptions_Defense = 0
                },
                new GamePlayerStats
                {
                    GameId = 2, PlayerId = 8, // Von Miller
                    PassingYards = 0, PassingTouchdowns = 0, Interceptions = 0,
                    RushingYards = 0, RushingTouchdowns = 0, RushingAttempts = 0,
                    ReceivingYards = 0, ReceivingTouchdowns = 0, Receptions = 0,
                    Tackles = 6, Sacks = 2.0, ForcedFumbles = 0, Interceptions_Defense = 1
                }
            };

            foreach (GamePlayerStats gps in gamePlayerStats)
            {
                context.GamePlayerStats.Add(gps);
            }
            context.SaveChanges();
        }
    }
}