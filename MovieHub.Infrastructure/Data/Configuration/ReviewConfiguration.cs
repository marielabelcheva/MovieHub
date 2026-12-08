using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MovieHub.Infrastructure.Data.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace MovieHub.Infrastructure.Data.Configuration
{
    public class ReviewConfiguration : IEntityTypeConfiguration<Review>
    {
        public void Configure(EntityTypeBuilder<Review> builder)
        {
            builder.ToTable("reviews");
            builder.Property(review => review.Id).HasColumnName("id");
            builder.Property(review => review.Rate).HasColumnName("rate");
            builder.Property(review => review.Content).HasColumnName("content");
            builder.Property(review => review.MovieId).HasColumnName("movie_id");
            builder.Property(review => review.UserId).HasColumnName("user_id");
        }
    }
}
