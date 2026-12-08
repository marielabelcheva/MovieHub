using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MovieHub.Infrastructure.Data.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace MovieHub.Infrastructure.Data.Configuration
{
    public class GenreConfiguration : IEntityTypeConfiguration<Genre>
    {
        public void Configure(EntityTypeBuilder<Genre> builder)
        {
            builder.ToTable("genres");
            builder.Property(genre => genre.Id).HasColumnName("id");
            builder.Property(genre => genre.Name).HasColumnName("name");

            //builder.HasData(...);
        }
    }
    {
    }
}
