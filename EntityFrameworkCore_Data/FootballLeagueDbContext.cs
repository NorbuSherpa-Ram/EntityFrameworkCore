using EntityFrameworkCore.Data.Configurations;
using EntityFrameworkCore.Domain;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
namespace EntityFrameworkCore.Data
{
    public class FootballLeagueDbContext : DbContext
    {
        public DbSet<Team> Teams { get; set; }
        public DbSet<League> Leagues { get; set; }
        public DbSet<Match> Matches { get; set; }
        public DbSet<Coach> Coaches { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            base.OnConfiguring(optionsBuilder);

            var connString = "Data Source=(localdb)\\MSSQLLocalDB;Initial Catalog=FootballLeagueDb;Integrated Security=True;Connect Timeout=30;Encrypt=True;Trust Server Certificate=False;Application Intent=ReadWrite;Multi Subnet Failover=False;Command Timeout=30";
            optionsBuilder.UseSqlServer(connString)
                .LogTo(Console.WriteLine, new[] { DbLoggerCategory.Database.Command.Name }, LogLevel.Information)
                .EnableSensitiveDataLogging();


            //we can use sqlite databse instead of sql server database
            //so that we can run this application on any platform like windows, linux, macos mobile etc without need of live database server
            //and call do when app start and no need to worry about miltiple migartioon since ef core ignore same migration if it is already applied to the database
            //using (FootballLeagueDbContext dbContext = new FootballLeagueDbContext())
            //{
            //  await dbContext.Database.MigrateAsync();
            //}
            //string dbPath = Path.Combine(FileSystem.AppDataDirectory, "FootballLeagueDb.db");
            //optionsBuilder.UseSqlite($"Data Source={dbPath}");
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            //FORM TEAM TO MATCH RELATIONSHIP
            modelBuilder.Entity<Team>()
                .HasMany(m => m.HomeMatcheList)
                .WithOne(m => m.HomeTeam)
                .HasForeignKey(m => m.HomeTeamId)
                .IsRequired()
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Team>()
                .HasMany(m => m.AwayMatcheList)
                .WithOne(m => m.AwayTeam)
                .HasForeignKey(m => m.AwayTeamId)
                .IsRequired()
                .OnDelete(DeleteBehavior.Restrict);

            //OR FORM MATCH TO TEAM RELATIONSHIP

            //modelBuilder.Entity<Match>()
            //    .HasOne(m => m.HomeTeam)
            //    .WithMany(t => t.HomeMatcheList)
            //    .HasForeignKey(m => m.HomeTeamId)
            //    .IsRequired()
            //    .OnDelete(DeleteBehavior.Restrict);

            //modelBuilder.Entity<Match>()
            //    .HasOne(m => m.AwayTeam)
            //    .WithMany(t => t.AwayMatcheList)
            //    .HasForeignKey(m => m.AwayTeamId)
            //    .IsRequired()
            //    .OnDelete(DeleteBehavior.Restrict);


            //Here I seeded League First then then Team
            //because Team has a foreign key to League
            //so it is necessary to seed League first then Team otherwise it will throw an error


            //ApplyConfiguration() is an EF Core method that lets you move entity configuration into a separate class
            //instead of writing everything inside OnModelCreating().
            //League Seed Data with Configuration
            modelBuilder.ApplyConfiguration(new LeagueSeedConfiguration());

            //Team Seed Data
            modelBuilder.Entity<Team>().HasData(
                new Team { Id = 1, TeamName = "Manchester United", LeagueId = 1 },
                new Team { Id = 2, TeamName = "Liverpool", LeagueId = 1 },
                new Team { Id = 3, TeamName = "Real Madrid", LeagueId = 2 }
            );
            modelBuilder.ApplyConfiguration(new CoachSeedConfiguration());

        }
    }
}
