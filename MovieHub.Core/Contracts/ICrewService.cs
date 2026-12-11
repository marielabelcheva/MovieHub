using MovieHub.Core.Models.CrewViewModels;
using MovieHub.Core.Models.Pagination;
using System;
using System.Collections.Generic;
using System.Text;

namespace MovieHub.Core.Contracts
{
    public interface ICrewService
    {
        public Pager Pager { get; set; }

        Task AddCrewAsync(CrewViewModel viewModel);
        Task AddMovieCrewAsync(Guid? crewId, Guid? movieId, string? role);
        Task<CrewViewModel> GetCrewDataAsync(Guid? crewId);
        Task<CrewViewModel> GetCrewDataByNameAsync(string? crewName);

        // data ot the models for returning a selectList in web progect
        //Task<IEnumerable<CrewViewModel>> GetAllCrewSelectListAsync();

        Task<IEnumerable<CrewViewModel>> GetAllCrewAsync(int page);
        Task<IEnumerable<CrewViewModel>> GetAllCrewInRoleAsync(string? role);
        Task<IEnumerable<CrewMoviesViewModel>> GetAllCrewMoviesInRoleAsync(Guid? crewId, string? role);
        Task<IEnumerable<CrewViewModel>> GetAllMovieCrewInRoleAsync(Guid? movieId, string? role);
        Task<CrewViewModel> EditCrewAsync(Guid? crewId);
        Task EditCrewAsync(CrewViewModel viewModel);
        Task DeleteCrewAsync(Guid? crewId);
        Task DeleteMovieCrewAsync(Guid? crewId, Guid? movieId, string? role);
    }
}
