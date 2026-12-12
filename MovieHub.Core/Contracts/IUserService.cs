using MovieHub.Core.Models.MovieViewModels;
using MovieHub.Core.Models.Pagination;
using MovieHub.Core.Models.UserViewModels;
using System;
using System.Collections.Generic;
using System.Text;

namespace MovieHub.Core.Contracts
{
    public interface IUserService
    {
        Pager Pager { get; set; }

        Task UpdateUserAsync(UserViewModel viewModel);
        Task DeleteUserAsync(string? id);
        Task<UserViewModel> GetUserByIdAsync(string? id);
        Task<IEnumerable<UserViewModel>> GetAllUsersAsync();
        Task<IEnumerable<MovieViewModel>> GetWatchedListAsync(int page, Guid? userId);
        Task MarkMovieAsWatchedAsync(Guid? movieId, string? userId);
        Task DeleteMovieFromWatchedAsync(Guid? movieId, string? userId);
    }
}
