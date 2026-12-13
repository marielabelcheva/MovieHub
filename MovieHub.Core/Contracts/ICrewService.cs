using MovieHub.Core.Models.CrewViewModels;
using MovieHub.Core.Models.Pagination;
using System;
using System.Collections.Generic;
using System.Text;

namespace MovieHub.Core.Contracts
{
    public interface ICrewService
    {
        Pager Pager { get; set; }

        Task AddCrewAsync(CrewViewModel viewModel);
        Task AddMovieCrewAsync(Guid? crewId, Guid? movieId, string? role);
        Task<CrewViewModel> GetCrewDataAsync(Guid? crewId);
        Task<CrewViewModel> GetCrewDataByNameAsync(string? crewName);
        Task<IEnumerable<CrewViewModel>> GetAllCrewAsync(int page);
        Task<IEnumerable<CrewViewModel>> GetAllCrewInRoleAsync(string? role, int page);
        //list of movies
        Task<IEnumerable<CrewMoviesViewModel>> GetAllCrewMoviesInRoleAsync(Guid? crewId, string? role);
        //list of crew of a movie
        Task<IEnumerable<CrewViewModel>> GetAllMovieCrewInRoleAsync(Guid? movieId, string? role);
        Task<IEnumerable<CrewViewModel>> GetAllMovieCrewAsync(Guid? movieId);
        Task<CrewViewModel> EditCrewAsync(Guid? crewId);
        Task EditCrewAsync(CrewViewModel viewModel);
        Task DeleteCrewAsync(Guid? crewId);
        Task DeleteMovieCrewAsync(Guid? crewId, Guid? movieId, string? role);
    }
}
