using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MovieHub.Infrastructure.Data.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace MovieHub.Infrastructure.Data.Configuration
{
    public class WatchedMoviesConfiguration : IEntityTypeConfiguration<Watched_Movies>
    {
        public void Configure(EntityTypeBuilder<Watched_Movies> builder)
        {
            builder.ToTable("watched_movies");
            builder.HasKey(movie => new { movie.MovieId, movie.UserId });
            builder.Property(movie => movie.MovieId).HasColumnName("movie_id");
            builder.Property(movie => movie.UserId).HasColumnName("user_id");
        }
    }
}
