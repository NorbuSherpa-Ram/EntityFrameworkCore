using EntityFrameworkCore.Domain;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;

namespace EntityFrameworkCore.Data.Configurations
{
    internal class CoachSeedConfiguration : IEntityTypeConfiguration<Coach>
    {
        public void Configure(EntityTypeBuilder<Coach> builder)
        {
            builder.HasData(
                new Coach { Id = 1, Name = "Jurgen Klopp" },
                new Coach { Id = 2, Name = "Pep Guardiola" },
                new Coach { Id = 3, Name = "Carlo Ancelotti" },
                new Coach { Id = 4, Name = "Zinedine Zidane" },
                new Coach { Id = 5, Name = "Jose Mourinho" }
            );
        }
    }
}
