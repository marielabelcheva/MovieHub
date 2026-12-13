using Microsoft.EntityFrameworkCore;
using MovieHub.Core.Contracts;
using MovieHub.Core.Models.Pagination;
using MovieHub.Core.Models.ReviewViewModels;
using MovieHub.Infrastructure.Data;
using MovieHub.Infrastructure.Data.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace MovieHub.Core.Services
{
    public class ReviewService(ApplicationDbContext dbContext) : IReviewService
    {
        private readonly ApplicationDbContext dbContext = dbContext;
        public Pager Pager { get; set; } = null!;

        public async Task AddReviewAsync(ReviewMovieViewModel viewModel)
        {
            var movie = await this.dbContext.Movies.FindAsync(viewModel.MovieId);
            var user = await this.dbContext.Users.FindAsync(viewModel.UserId);

            if (movie != null && user != null)
            {
                Review review = new()
                {
                    Id = Guid.NewGuid(),
                    Rate = viewModel.Rate,
                    Content = viewModel.Content,
                    Movie = movie,
                    User = user
                };

                await this.dbContext.Reviews.AddAsync(review);
                await this.dbContext.SaveChangesAsync();
            }
            else { throw new NullReferenceException("Invalid movie or user Id!"); }
        }

        public async Task DeleteReview(Guid reviewId, string? userId)
        {
            var review = await this.dbContext.Reviews.FindAsync(reviewId);

            if (review != null)
            {
                if (review.UserId == userId || review.UserId == "06f7430b-dfbf-42ed-9618-20f2cfd24875")
                {
                    this.dbContext.Reviews.Remove(review);
                    await this.dbContext.SaveChangesAsync();
                }
                else { throw new AccessViolationException("Cannot delete other user's reviews!"); }
            }
            else { throw new NullReferenceException("Invalid review ID"); }
        }

        public async Task<ReviewMovieViewModel> EditReviewAsync(Guid? id)
        {
            var review = await this.dbContext.Reviews.FindAsync(id);

            if (review != null)
            {
                return new ReviewMovieViewModel()
                {
                    Id = review.Id,
                    Rate = review.Rate,
                    Content = review.Content,
                    MovieId = review.MovieId,
                    UserId = review.UserId
                };
            }
            throw new NullReferenceException("Invalid review ID");
        }

        public async Task EditReviewAsync(ReviewMovieViewModel viewModel)
        {
            var review = await this.dbContext.Reviews.FindAsync(viewModel.Id);

            if (review != null)
            {
                review.Rate = viewModel.Rate;
                review.Content = viewModel.Content;

                await this.dbContext.SaveChangesAsync();
            }
            else { throw new NullReferenceException("Invalid review ID"); }
        }

        public async Task<IEnumerable<ReviewMovieViewModel>> GetAllReviewsOfAMovie(Guid? movieId)
        {
            var movie = await this.dbContext.Movies.FindAsync(movieId);

            if (movie != null)
            {
                return await this.dbContext.Reviews.Where(r => r.MovieId == movie.Id).Select(review => new ReviewMovieViewModel()
                {
                    Id = review.Id,
                    Rate = review.Rate,
                    Content = review.Content,
                    MovieId = movie.Id,
                    UserId = review.UserId,
                    Username = review.User!.UserName,
                    UserPicture = review.User.ProfilePictureUrl
                }).ToListAsync();
            }
            throw new NullReferenceException("Invalid movie ID");
        }

        public async Task<IEnumerable<ReviewMovieViewModel>> GetAllReviewsOfAUser(string? userId)
        {
            var user = await this.dbContext.Users.FindAsync(userId);

            if (user != null)
            {
                return await this.dbContext.Reviews.Where(r => r.UserId == user.Id).Select(review => new ReviewMovieViewModel()
                {
                    Id = review.Id,
                    Rate = review.Rate,
                    Content = review.Content,
                    MovieId = review.MovieId,
                    UserId = review.UserId
                }).ToListAsync();
            }
            throw new NullReferenceException("Invalid user ID");
        }
    }
}
