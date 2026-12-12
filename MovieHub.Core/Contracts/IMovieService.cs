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
        Task<IEnumerable<MovieViewModel>> GetAllMoviesAsync(int page);
        Task<MovieDataViewModel> GetMovieDataAsync(Guid? movieId);
        Task<IEnumerable<MovieViewModel>> GetAllMoviesByTitleAsync(string? title, int page);
        Task<IEnumerable<MovieViewModel>> GetMoviesByRatingAsync(double? rating, int page);
        Task<IEnumerable<MovieViewModel>> GetMoviesByReleaseYearAsync(DateTime? releaseDate, int page);
        Task<IEnumerable<MovieViewModel>> GetMoviesByDurationAsync(int? durationInMinutes, int page);
        Task<IEnumerable<MovieViewModel>> GetMoviesByLanguageAsync(string? language, int page);
        Task<IEnumerable<MovieViewModel>> GetMoviesByCountryAsync(string? country, int page);
        Task<IEnumerable<MovieViewModel>> GetMoviesByProductionCompanyAsync(string? productionCompany, int page);
        Task<IEnumerable<MovieViewModel>> GetMoviesByCertificationAsync(string? certification, int page);
        Task<EditMovieViewModel> EditMovieAsync(Guid? movieId);
        Task EditMovieAsync(EditMovieViewModel viewModel);
        Task DeleteMovieAsync(Guid? movieId);

    }
}
