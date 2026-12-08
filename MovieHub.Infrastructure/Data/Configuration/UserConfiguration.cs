using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MovieHub.Infrastructure.Data.Entities;
using System;
using System.Collections.Generic;
using System.Text;
using static MovieHub.Infrastructure.Data.Constants.EntityConstraints.UserConstraints;

namespace MovieHub.Infrastructure.Data.Configuration
{
    public class UserConfiguration : IEntityTypeConfiguration<User>
    {
        public void Configure(EntityTypeBuilder<User> builder)
        {
            builder.Property(user => user.UserName).HasMaxLength(UserNameMaxLength);
            builder.Property(user => user.Email).HasMaxLength(EmailMaxLength).IsRequired();

            builder.HasData(CreateUsers());
        }

        private static List<User> CreateUsers()
        {
            List<User> users = new List<User>();
            PasswordHasher<User> hasher = new PasswordHasher<User>();

            User user = new User()
            {
                Id = "7376f12c-855e-40ba-a5d5-d6a993022bf3",
                FirstName = "Test",
                LastName = "User",
                UserName = "test01",
                NormalizedUserName = "TEST01",
                Email = "test@gmail.com",
                NormalizedEmail = "TEST@GMAIL.COM"
            };

            user.PasswordHash = hasher.HashPassword(user, "test01@");
            users.Add(user);

            user = new User()
            {
                Id = "06f7430b-dfbf-42ed-9618-20f2cfd24875",
                FirstName = "Admin",
                LastName = "User",
                UserName = "admin",
                NormalizedUserName = "ADMIN",
                Email = "admin@gmail.com",
                NormalizedEmail = "ADMIN@GMAIL.COM"
            };

            user.PasswordHash = hasher.HashPassword(user, "Admin05@");
            users.Add(user);
            return users;
        }
    }
}
