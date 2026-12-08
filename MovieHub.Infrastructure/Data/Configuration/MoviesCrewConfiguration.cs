using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MovieHub.Infrastructure.Data.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace MovieHub.Infrastructure.Data.Configuration
{
    public class MoviesCrewConfiguration : IEntityTypeConfiguration<Movies_Crew>
    {
        public void Configure(EntityTypeBuilder<Movies_Crew> builder)
        {
            builder.ToTable("movies_crew");
            builder.HasKey(movie => new { movie.MovieId, movie.CrewId });
            builder.Property(movie => movie.MovieId).HasColumnName("movie_id");
            builder.Property(movie => movie.CrewId).HasColumnName("crew_id");
            builder.Property(movie => movie.CrewRole).HasColumnName("crew_role");

            //builder.HasData(...);
        }
    }
}
