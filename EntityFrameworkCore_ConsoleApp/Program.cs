using EntityFrameworkCore.Data;
using EntityFrameworkCore.Domain;
using EntityFrameworkCore.Domain.DTO;
using Microsoft.EntityFrameworkCore;
namespace EntityFrameworkCore.Console
{
    internal class Program
    {
        public static readonly FootballLeagueDbContext context = new FootballLeagueDbContext();

        static async Task Main(string[] args)
        {
            //SAVING DATA INTO DATABASE
            //League league = AddNewData();

            //Team newTeam = new Team
            //{
            //    TeamName = "Real Madrid",
            //    LeagueId = 1,
            //    Coach = new Coach { Name = "Carlo Ancelotti" }
            //};

            //await context.Teams.AddAsync(newTeam);
            //await context.SaveChangesAsync();


            //FilterData();
            //await FilterData();

            //UPDATE DATA INTO DATABASE
            //await UpdateData();

            //Filtering With Like conditaion 
            //await GetDataThatContain();

            //DELETE DATA FROM DATABASE//by default delete behavior is cascade delete,
            //await DeleteData();

            //RETREAVE DATA FROM MULTIPLE TEBLE WITH SINGE COMMAND 
            //await IncludeCommand();

            //PROJECTION QUERY
            //await Projection();

            //FILTER DATE WITH BASE ON DATA IT CONTAIN IN ANOTHER TABLE
           // await FilteringDataWithRelatedTableDataContain();

        }

        private static async Task FilteringDataWithRelatedTableDataContain()
        {
            //this is not inlcudign the data form the team table but it is filtering the league table based on the team table data
            //so it try to access teamDate like item.Teamlist it will not get the date since it is not included but it will filter the league table based on the team table data
            var leagueWithTeamContaining = await context.Leagues.AsNoTracking()
                .Where(l => l.TeamList.Any(x => x.TeamName.Contains("Real")))
                .ToListAsync();

            foreach (var item in leagueWithTeamContaining)
                System.Console.WriteLine($"League Id: {item.Id}, League Name: {item.LeagueName}");

            //this filter team base on the league table data and it is including the league table data as well
            //so we can access the league table data as well since it is included in the query
            var teamWithLeagueContaining = await context.Teams.AsNoTracking()
                .Where(t => t.League.LeagueName.Contains("Pre"))
                .Include(t => t.League)
                .ToListAsync();

            foreach (var item in teamWithLeagueContaining)
                System.Console.WriteLine($"Team Id: {item.Id}, Team Name: {item.TeamName}, League Name: {item.League.LeagueName}");
        }

        private static async Task Projection()
        {
            //CAN CONVERT THE DATA INTO ANY TYPE LIKE DTO OR ANONYMOUS TYPE
            var teamName = await context.Teams.AsNoTracking().Select(t => t.TeamName).ToListAsync();
            foreach (var item in teamName)
                System.Console.WriteLine($"Team Name: {item}");

            //Even though we are not including the related entities in the query,
            // Accessing navigation properties inside Select() causes EF Core to
            // translate them into SQL JOINs at query time — a single query.
            // No entities are materialized, no tracking, no lazy loading proxies involved.
            // AsNoTracking() makes lazy loading impossible anyway.
            var teamDetail = await context.Teams.AsNoTracking().
                Select(t => new TeamDetail
                {
                    TeamName = t.TeamName,
                    CoachName = t.Coach.Name,
                    LeagueName = t.League.LeagueName
                }).ToListAsync();

            foreach (var item in teamDetail)
                System.Console.WriteLine($"Team Name: {item.TeamName}, Coach Name: {item.CoachName}, League Name: {item.LeagueName}");
        }

        private static async Task IncludeCommand()
        {
            //Basically it join the table 
            //I can use Multiple .Include with each condition as well 
            //get data form league table and include team table data as well 
            //if i filter league it will inlcude only teams that belong to that league
            //if keep tracking it will tack all the data and even though second(explecilty including and it ) and last query not including league it will include 
            var leagueWithTeams = await context.Leagues.AsNoTracking().Include(l => l.TeamList).ToListAsync();
            var teamAndLeague = await context.Teams.AsNoTracking().Where(t => t.Id == 1).Include(t => t.League).FirstOrDefaultAsync();
            var teamAndCoach = await context.Teams.AsNoTracking().Where(t => t.Id == 1).Include(t => t.Coach).FirstOrDefaultAsync();

            //then include allows to access then child property of the included entity. 
            var teamCoachThenIncludeClindOfCoach = await context.Teams.AsNoTracking()
                .Where(t => t.Id == 1)
                .Include(t => t.HomeMatcheList).ThenInclude(i => i.AwayTeam)
                .Include(t => t.AwayMatcheList).ThenInclude(i => i.HomeTeam)
                .FirstOrDefaultAsync();
        }

        private static async Task DeleteData()
        {
            //so when we delete a league, all teams associated with that league will also be deleted.
            //we change that by change OnDelete Behaviour in the migration file. and may be have differetn way as well 
            var league = await context.Leagues.Where(l => l.Id == 4).FirstOrDefaultAsync();
            context.Leagues.Remove(league);
            await context.SaveChangesAsync();
        }

        private static async Task GetDataThatContain()
        {
            //GIVE ALL THE LEAGUE NAME STARTING WITH "pre"
            var leagueName = "pre";
            //List<League> likeLeague = await context.Leagues.Where(l => EF.Functions.Like(l.LeagueName, $"{leagueName}%")).ToListAsync();
            List<League> likeLeague = await context.Leagues.Where(l => l.LeagueName.StartsWith(leagueName)).ToListAsync();
            System.Console.WriteLine($"FILTERED LEAGUE ARE LIKE {leagueName}");
            foreach (League item in likeLeague)
            {
                System.Console.WriteLine($"Like League: Id: {item.Id}, League: {item.LeagueName}");
            }
        }

        private static async Task UpdateData()
        {
            //League league = await context.Leagues.AsTracking().Where(l => l.Id == 4).FirstOrDefaultAsync();
            //DEFAULT TRACKING BEHAVIOR IS TRACKING, SO WE DON'T NEED TO USE AsTracking() METHOD.
            League league = await context.Leagues.Where(l => l.Id == 4).FirstOrDefaultAsync();
            league.LeagueName = "Update League";
            // UPDATE DATA
            // We don't need Update() when retrieving an entity normally because EF Core tracks it by default.
            // SaveChangesAsync() automatically detects changes and updates the database.
            //
            // We need Update() when:
            // 1. We retrieve an entity using AsNoTracking() and want to update it.
            // 2. We create a new object using the existing database record's ID
            //    instead of retrieving the original entity.
            //
            // Update() attaches the entity to the DbContext and marks it as Modified.
            // IMPORTANT: Update() marks all properties as Modified, not just changed properties.

            // context.Update(league);
            context.SaveChanges();

            League updatedLeague = await context.Leagues.Where(l => l.Id == 4).FirstOrDefaultAsync();
            System.Console.WriteLine($"Updated League: Id: {updatedLeague.Id}, League: {updatedLeague.LeagueName}");
        }

        private static async Task FilterData()
        {
            //FILTERING DATA FROM DATABASE
            List<League> filteredLeague = await context.Leagues.Where(l => l.LeagueName == "La Liga").ToListAsync();
            System.Console.WriteLine("FILTERED LEAGUE ARE");
            foreach (League item in filteredLeague)
                System.Console.WriteLine($"Id: {item.Id}, League: {item.LeagueName}");
        }

        private static async Task GetAllData()
        {
            //why we are doing to list 
            // List<League> leagues = context.Leagues this leave database connection open and it will not close until the context is disposed.
            // To avoid this, we can use ToList() to materialize the query and close the connection.
            List<League> leagues = await context.Leagues.ToListAsync();

            foreach (League item in leagues)
            {
                System.Console.WriteLine($"Id: {item.Id}, League: {item.LeagueName}");
            }
        }

        private static async Task<League> AddNewData()
        {
            var league = new League { LeagueName = "La Liga" };
            context.Leagues.Add(league);
            context.Leagues.Add(new League { LeagueName = "Premier League" });
            await context.SaveChangesAsync();
            return league;
        }
    }
}
