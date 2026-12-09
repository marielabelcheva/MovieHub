using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MovieHub.Infrastructure.Data.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace MovieHub.Infrastructure.Data.Configuration
{
    public class MovieConfiguration : IEntityTypeConfiguration<Movie>
    {
        public void Configure(EntityTypeBuilder<Movie> builder)
        {
            builder.ToTable("movies");
            builder.Property(movie => movie.Id).HasColumnName("id");
            builder.Property(movie => movie.ReleaseDate).HasColumnName("release_date");
            builder.Property(movie => movie.Title).HasColumnName("title");
            builder.Property(movie => movie.Tagline).HasColumnName("tagline");
            builder.Property(movie => movie.Description).HasColumnName("description");
            builder.Property(movie => movie.DurationInMinutes).HasColumnName("duration_minutes");
            builder.Property(movie => movie.OriginalLanguage).HasColumnName("original_language");
            builder.Property(movie => movie.Countries).HasColumnName("Countries");
            builder.Property(movie => movie.ProductionCompanies).HasColumnName("production_companies");
            builder.Property(movie => movie.AverageRanting).HasColumnName("average_rating");
            builder.Property(movie => movie.Votes).HasColumnName("votes");
            builder.Property(movie => movie.PosterUrl).HasColumnName("poster_url");
            builder.Property(movie => movie.Certification).HasColumnName("certification_US");
        }
    }
}
