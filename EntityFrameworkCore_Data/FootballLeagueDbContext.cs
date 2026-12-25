using EntityFrameworkCore.Domain;
using Microsoft.EntityFrameworkCore;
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

        }
    }
}
