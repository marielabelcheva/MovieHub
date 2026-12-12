using MovieHub.Core.Models.ReviewViewModels;
using System;
using System.Collections.Generic;
using System.Text;

namespace MovieHub.Core.Contracts
{
    public interface IReviewService
    {
        Task<IEnumerable<ReviewMovieViewModel>> GetAllReviewOfAMovie(Guid? movieId);
    }
}
