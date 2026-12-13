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

        private static void RateMovie(Movie? movie, int? rate)
        {
            if (rate == 0) { return; }

            double? currentSum = movie!.AverageRanting * movie.Votes;
            int? updatedVotes = movie.Votes + 1;

            movie.AverageRanting = (currentSum + rate) / updatedVotes;
            movie.Votes = updatedVotes;
        }
        private static void DeleteRateOfMovie(Movie? movie, int? rate)
        {
            if (rate == 0) { return; }

            double? currentSum = movie!.AverageRanting * movie.Votes;
            int? updatedVotes = movie.Votes - 1;

            movie.AverageRanting = updatedVotes > 0 ? (currentSum - rate) / updatedVotes : 0d;
            movie.Votes = updatedVotes;
        }

        public async Task AddReviewAsync(ReviewMovieViewModel viewModel)
        {
            var movie = await this.dbContext.Movies.FindAsync(viewModel.MovieId);
            var user = await this.dbContext.Users.FindAsync(viewModel.UserId);

            if (movie != null && user != null)
            {
                Review review = new()
                {
                    Id = Guid.NewGuid(),
                    Rate = viewModel.Rate ?? 0,
                    Content = viewModel.Content,
                    Movie = movie,
                    User = user
                };

                await this.dbContext.Reviews.AddAsync(review);
                RateMovie(movie, review.Rate);
                await this.dbContext.SaveChangesAsync();

            }
            else { throw new NullReferenceException("Invalid movie or user Id!"); }
        }

        public async Task DeleteReviewAsync(Guid reviewId, string? userId)
        {
            var review = await this.dbContext.Reviews.Include(r => r.Movie).FirstOrDefaultAsync(r => r.Id == reviewId);

            if (review != null)
            {
                if (review.UserId == userId || userId == "06f7430b-dfbf-42ed-9618-20f2cfd24875")
                {
                    this.dbContext.Reviews.Remove(review);
                    DeleteRateOfMovie(review.Movie, review.Rate);
                    await this.dbContext.SaveChangesAsync();
                }
                else { throw new UnauthorizedAccessException("Cannot delete other user's reviews!"); }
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
            var review = await this.dbContext.Reviews.Include(r => r.Movie).FirstOrDefaultAsync(r => r.Id == viewModel.Id);

            if (review != null)
            {
                review.Content = viewModel.Content;
                if (review.Rate != viewModel.Rate)
                {
                    DeleteRateOfMovie(review.Movie, review.Rate);
                    review.Rate = viewModel.Rate;
                    RateMovie(review.Movie, review.Rate);
                }
                await this.dbContext.SaveChangesAsync();
            }
            else { throw new NullReferenceException("Invalid review ID"); }
        }

        public async Task<IEnumerable<ReviewMovieViewModel>> GetAllReviewsOfAMovieAsync(Guid? movieId)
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

        public async Task<IEnumerable<ReviewMovieViewModel>> GetAllReviewsOfAUserAsync(string? userId)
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
