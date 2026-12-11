using MovieHub.Core.Models.GenreViewModels;
using MovieHub.Core.Models.MovieViewModels;
using MovieHub.Core.Models.Pagination;
using System;
using System.Collections.Generic;
using System.Text;

namespace MovieHub.Core.Contracts
{
    public interface IGenreService
    {
        public Pager Pager { get; set; }

        Task AddGenreAsync(GenreViewModel viewModel);
        Task AddMovieGenreAsync(Guid? genreId, Guid? movieId);
        Task<IEnumerable<GenreViewModel>> GetAllGenresAsync(int page);
        Task<IEnumerable<MovieViewModel>> GetAllMoviesFromGenreAsync(Guid? genreId, int page);
        Task<IEnumerable<MovieViewModel>> GetAllMoviesFromGenreAsync(string? genreName, int page);
        Task<IEnumerable<GenreViewModel>> GetAllGenresOfAMovieAsync(Guid? movieId);
        Task<GenreViewModel> EditGenreAsync(Guid? genreId);
        Task EditGenreAsync(GenreViewModel viewModel);
        Task DeleteGenreAsync(Guid? genreId);
        Task DeleteMovieGenreAsync(Guid? genreId, Guid? movieId);
    }
}
