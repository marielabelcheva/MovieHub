using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MovieHub.Infrastructure.Data.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace MovieHub.Infrastructure.Data.Configuration
{
    public class CrewConfiguration : IEntityTypeConfiguration<Crew>
    {
        public void Configure(EntityTypeBuilder<Crew> builder)
        {
            builder.ToTable("crew");
            builder.Property(crew => crew.Id).HasColumnName("id");
            builder.Property(crew => crew.Name).HasColumnName("name");
            builder.Property(crew => crew.Jobs).HasColumnName("jobs");
            builder.Property(crew => crew.ImageUrl).HasColumnName("image_url");

            //builder.HasData(...);
        }
    }
}
