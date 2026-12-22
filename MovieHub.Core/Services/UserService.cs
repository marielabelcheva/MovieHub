using Microsoft.EntityFrameworkCore;
using MovieHub.Core.Contracts;
using MovieHub.Core.Models.MovieViewModels;
using MovieHub.Core.Models.Pagination;
using MovieHub.Core.Models.UserViewModels;
using MovieHub.Infrastructure.Data;
using MovieHub.Infrastructure.Data.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace MovieHub.Core.Services
{
    public class UserService(ApplicationDbContext dbContext, IImageService imageService) : IUserService
    {
        private readonly ApplicationDbContext dbContext = dbContext;
        private readonly IImageService images = imageService;

        public Pager Pager { get; set; } = null!;

        public async Task DeleteUserAsync(string? id)
        {
            User? user = await this.dbContext.Users.FindAsync(id);

            if (user != null)
            {
                this.dbContext.Users.Remove(user);
                await this.dbContext.SaveChangesAsync();
            }

            else { throw new NullReferenceException("Invalid User ID"); } 
        }

        public async Task<IEnumerable<UserViewModel>> GetAllUsersAsync()
        {
            return await this.dbContext.Users.Where(u => u.UserName != "admin").Select(user => new UserViewModel()
            {
                Id = user.Id,
                FirstName = user.FirstName,
                LastName = user.LastName,
                UserName = user.UserName,
                Email = user.Email,
                ProfilePictureURL = user.ProfilePictureUrl
            }).ToListAsync();
        }

        public async Task<UserViewModel> GetUserByIdAsync(string? id)
        {
            User? user = await this.dbContext.Users.FindAsync(id);

            if (user != null)
            {
                return new UserViewModel()
                {
                    Id = user.Id,
                    FirstName = user.FirstName,
                    LastName = user.LastName,
                    UserName = user.UserName,
                    Email = user.Email,
                    ProfilePictureURL = user.ProfilePictureUrl
                };
            }

            throw new NullReferenceException("Invalid user ID");
        }

        public async Task UpdateUserAsync(UserViewModel viewModel)
        {
            User? user = await this.dbContext.Users.FindAsync(viewModel.Id);

            if (user != null)
            {
                user.FirstName = viewModel.FirstName;
                user.LastName = viewModel.LastName;
                user.Email = viewModel.Email;
                user.ProfilePictureUrl = viewModel.ProfilePicture != null ?
                    await this.images.UploadImageAsync(viewModel.ProfilePicture, "users", user) : viewModel.ProfilePictureURL;

                await this.dbContext.SaveChangesAsync();
            }
            else { throw new NullReferenceException("Invalid User ID!"); }
        }
    }
}
