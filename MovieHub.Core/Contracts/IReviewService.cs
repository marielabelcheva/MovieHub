using MovieHub.Core.Models.Pagination;
using MovieHub.Core.Models.ReviewViewModels;
using System;
using System.Collections.Generic;
using System.Text;

namespace MovieHub.Core.Contracts
{
    public interface IReviewService
    {
        Pager Pager { get; set; }

        Task AddReviewAsync(ReviewMovieViewModel viewModel);
        Task<ReviewMovieViewModel> EditReviewAsync(Guid? id);
        Task EditReviewAsync(ReviewMovieViewModel viewModel);
        Task<IEnumerable<ReviewMovieViewModel>> GetAllReviewsOfAMovieAsync(Guid? movieId);
        Task<IEnumerable<ReviewMovieViewModel>> GetAllReviewsOfAUserAsync(string? userId);
        Task DeleteReviewAsync(Guid reviewId, string? userId);
    }
}
