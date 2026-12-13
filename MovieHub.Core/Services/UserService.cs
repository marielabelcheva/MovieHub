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

        public async Task DeleteMovieFromWatchedAsync(Guid? movieId, string? userId)
        {
            var movie = await this.dbContext.Watched_Movies.FindAsync(movieId, userId);

            if (movie != null)
            {
                this.dbContext.Watched_Movies.Remove(movie);
                await this.dbContext.SaveChangesAsync();
            }
            else { throw new NullReferenceException("Invalid Movie User relationship!"); }
        }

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
            return await this.dbContext.Users.Select(user => new UserViewModel()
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

        public async Task<IEnumerable<MovieViewModel>> GetWatchedListAsync(int page, Guid? userId)
        {
            User? user = await this.dbContext.Users.FindAsync(userId);

            if (user != null)
            {
                int totalItems = await this.dbContext.Watched_Movies.Where(u => u.UserId == user.Id).CountAsync();
                this.Pager = new Pager(totalItems, page);
                int skipItems = (page - 1) * this.Pager.PageSize;

                return await this.dbContext.Watched_Movies.Where(u => u.UserId == user.Id)
                    .Skip(skipItems).Take(this.Pager.PageSize)
                    .Select(movie => new MovieViewModel()
                    {
                        Id = movie.MovieId,
                        Title = movie.Movie!.Title,
                        Rating = movie.Movie.AverageRanting,
                        ThumbnailUrl = movie.Movie.PosterUrl,
                        ReleaseDate = movie.Movie.ReleaseDate
                    }).ToListAsync();
            }

            throw new NullReferenceException("Invalid user ID");
        }

        public async Task MarkMovieAsWatchedAsync(Guid? movieId, string? userId)
        {
            var movie = await this.dbContext.Movies.FindAsync(movieId);
            User? user = await this.dbContext.Users.FindAsync(userId);

            if (movie != null && user != null)
            {
                await this.dbContext.Watched_Movies.AddAsync(new()
                {
                    Movie = movie,
                    User = user
                });
                await this.dbContext.SaveChangesAsync();
            }
            else { throw new NullReferenceException("Invalid Movie or User ID!"); }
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
