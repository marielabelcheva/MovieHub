using MovieHub.Core.Models.MovieViewModels;
using MovieHub.Core.Models.Pagination;
using System;
using System.Collections.Generic;
using System.Text;

namespace MovieHub.Core.Contracts
{
    public interface IMovieService
    {
        Pager Pager { get; set; }

        Task AddMovieAsync(MovieDataViewModel viewModel);
        Task<IEnumerable<MovieViewModel>> GetByFiltersAsync(FilterMovieViewModel? filters, int page);
        Task<MovieDataViewModel> GetMovieDataAsync(Guid? movieId);
        Task<EditMovieViewModel> EditMovieAsync(Guid? movieId);
        Task EditMovieAsync(EditMovieViewModel viewModel);
        Task DeleteMovieAsync(Guid? movieId);
    }
}
