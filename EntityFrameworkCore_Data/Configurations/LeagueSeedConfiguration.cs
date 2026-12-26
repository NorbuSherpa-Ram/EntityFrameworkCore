using EntityFrameworkCore.Domain;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;

namespace EntityFrameworkCore.Data.Configurations
{
    public class LeagueSeedConfiguration : IEntityTypeConfiguration<League>
    {
        public void Configure(EntityTypeBuilder<League> builder)
        {
            builder.HasData(
                new League { Id = 1, LeagueName = "English Premier League" },
                new League { Id = 2, LeagueName = "La Liga" },
                new League { Id = 3, LeagueName = "Bundesliga" }
            );
        }
    }
}
