using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;

namespace MovieHub.Infrastructure.Data.Configuration
{
    public class UsersRolesConfiguration : IEntityTypeConfiguration<IdentityUserRole<string>>
    {
        public void Configure(EntityTypeBuilder<IdentityUserRole<string>> builder) 
        { 
            builder.HasData(GiveUsersRoles()); 
        }

        private List<IdentityUserRole<string>> GiveUsersRoles()
        {
            var users = new List<IdentityUserRole<string>>();

            users.Add(new IdentityUserRole<string>()
            {
                RoleId = "1dcab376-7fa5-4514-8528-c0bc09e12627",
                UserId = "06f7430b-dfbf-42ed-9618-20f2cfd24875"
            });

            users.Add(new IdentityUserRole<string>()
            {
                RoleId = "fe6c24e5-83c3-43bb-9c8a-21b7338c6af6",
                UserId = "7376f12c-855e-40ba-a5d5-d6a993022bf3"
            });

            return users;
        }
    }
}
