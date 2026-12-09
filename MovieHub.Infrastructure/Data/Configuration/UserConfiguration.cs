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

            User user = new User()
            {
                Id = "7376f12c-855e-40ba-a5d5-d6a993022bf3",
                FirstName = "Test",
                LastName = "User",
                UserName = "test01",
                NormalizedUserName = "TEST01",
                Email = "test@gmail.com",
                NormalizedEmail = "TEST@GMAIL.COM",
                SecurityStamp = "11111111-1111-1111-1111-111111111111",
                ConcurrencyStamp = "22222222-2222-2222-2222-222222222222",
                PasswordHash = "AQAAAAIAAYagAAAAEHQY4Y5P0cG9M2kL8nV1xR7sT3wZ6yB9cD2eF4gH6jK8lM0nP2qR4sT6vW8xY0zA=="
            };
            users.Add(user);

            user = new User()
            {
                Id = "06f7430b-dfbf-42ed-9618-20f2cfd24875",
                FirstName = "Admin",
                LastName = "User",
                UserName = "admin",
                NormalizedUserName = "ADMIN",
                Email = "admin@gmail.com",
                NormalizedEmail = "ADMIN@GMAIL.COM",
                SecurityStamp = "33333333-3333-3333-3333-333333333333",
                ConcurrencyStamp = "44444444-4444-4444-4444-444444444444",
                PasswordHash = "AQAAAAIAAYagAAAAEM9xK2pL7vR4tY1wZ6nB3cF8hJ5kM2qS9vX4zC7eG1iL3oN6pR8tV0wY2zB5dF=="
            };
            users.Add(user);

            return users;
        }
    }
}
