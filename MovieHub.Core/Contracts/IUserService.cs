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
        //Pager Pager { get; set; }

        Task UpdateUserAsync(UserViewModel viewModel);
        Task DeleteUserAsync(string? id);
        Task<UserViewModel> GetUserByIdAsync(string? id);
        Task<IEnumerable<UserViewModel>> GetAllUsersAsync();
    }
}
