using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MovieHub.Infrastructure.Data.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace MovieHub.Infrastructure.Data.Configuration
{
    public class MoviesGenreConfiguration : IEntityTypeConfiguration<Movies_Genre>
    {
        public void Configure(EntityTypeBuilder<Movies_Genre> builder)
        {
            builder.ToTable("movies_genres");
            builder.HasKey(movie => new { movie.MovieId, movie.GenreId });
            builder.Property(movie => movie.MovieId).HasColumnName("movie_id");
            builder.Property(movie => movie.GenreId).HasColumnName("genre_id");

            //builder.HasData(...);
        }
    }
}
