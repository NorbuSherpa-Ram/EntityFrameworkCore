using EntityFrameworkCore.Data;
using EntityFrameworkCore.Domain;
using Microsoft.EntityFrameworkCore;
namespace EntityFrameworkCore.Console
{
    internal class Program
    {
        public static readonly FootballLeagueDbContext context = new FootballLeagueDbContext();

        static async Task Main(string[] args)
        {

            //SAVING DATA INTO DATABASE
            //var league = new League { LeagueName = "La Liga" };
            //context.Leagues.Add(league);
            //context.Leagues.Add(new League { LeagueName = "Premier League" });
            //context.SaveChanges();



            //why we are doing to list 
            // List<League> leagues = context.Leagues this leave database connection open and it will not close until the context is disposed.
            // To avoid this, we can use ToList() to materialize the query and close the connection.
            List<League> leagues = context.Leagues.ToList();

            foreach (League item in leagues)
            {
                System.Console.WriteLine($"Id: {item.Id}, League: {item.LeagueName}");
            }

            //FILTERING DATA FROM DATABASE
            List<League> filteredLeague = await context.Leagues.Where(l => l.LeagueName == "La Liga").ToListAsync();
            System.Console.WriteLine("FILTERED LEAGUE ARE");
            foreach (League item in filteredLeague)
                System.Console.WriteLine($"Id: {item.Id}, League: {item.LeagueName}");


            //UPDATE DATA INTO DATABASE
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

            //Filtering With Like conditaion 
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
    }
}
