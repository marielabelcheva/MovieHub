using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;

namespace MovieHub.Infrastructure.Data.Configuration
{
    public class RoleConfiguration : IEntityTypeConfiguration<IdentityRole>
    {
        public void Configure(EntityTypeBuilder<IdentityRole> builder) 
        { 
            builder.HasData(CreateRoles()); 
        }

        private static List<IdentityRole> CreateRoles()
        {
            List<IdentityRole> roles = new List<IdentityRole>();

            roles.Add(new IdentityRole()
            {
                Id = "1dcab376-7fa5-4514-8528-c0bc09e12627",
                Name = "Administrator",
                NormalizedName = "ADMINISTRATOR"
            });

            roles.Add(new IdentityRole()
            {
                Id = "fe6c24e5-83c3-43bb-9c8a-21b7338c6af6",
                Name = "Client",
                NormalizedName = "CLIENT"
            });

            return roles;
        }
    }
}

