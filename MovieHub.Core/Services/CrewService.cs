using Microsoft.EntityFrameworkCore;
using MovieHub.Core.Contracts;
using MovieHub.Core.Models.CrewViewModels;
using MovieHub.Core.Models.Pagination;
using MovieHub.Infrastructure.Data;
using MovieHub.Infrastructure.Data.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace MovieHub.Core.Services
{
    public class CrewService(ApplicationDbContext dbContext, IImageService imageService) : ICrewService
    {
        private readonly ApplicationDbContext dbContext = dbContext;
        private readonly IImageService images = imageService;

        public Pager Pager { get; set; } = null!;

        public async Task AddCrewAsync(CrewViewModel viewModel)
        {
            Crew crew = new()
            {
                Id = Guid.NewGuid(),
                Name = viewModel.Name.Trim(),
                Jobs = viewModel.Jobs
            };

            if (!await this.dbContext.Crew.AnyAsync(c => c.Name!.ToLower() == crew.Name.ToLower()))
            {
                crew.ImageUrl = await this.images.UploadImageAsync(viewModel.Image, "crew", crew);

                await this.dbContext.Crew.AddAsync(crew);
                await this.dbContext.SaveChangesAsync();
            }
            else
            {
                throw new InvalidOperationException($"Crew with name {crew.Name} already exists.");
            }
        }

        public async Task AddMovieCrewAsync(Guid? crewId, Guid? movieId, string? role)
        {
            Crew? crew = await this.dbContext.Crew.FindAsync(crewId);
            Movie? movie = await this.dbContext.Movies.FindAsync(movieId);

            if (crew != null && movie != null)
            {
                Movies_Crew movieCrew = new()
                {
                    CrewId = crew.Id,
                    MovieId = movie.Id,
                    CrewRole = role?.Trim() ?? string.Empty
                };

                if (!await this.dbContext.Movies_Crew.AnyAsync(mc => mc.CrewId == crew.Id && mc.MovieId == movie.Id 
                && mc.CrewRole!.ToLower() == movieCrew.CrewRole.ToLower()))
                {
                    if(!crew.Jobs.Contains(movieCrew.CrewRole)) { crew.Jobs.Add(movieCrew.CrewRole); }

                    await this.dbContext.Movies_Crew.AddAsync(movieCrew);
                    await this.dbContext.SaveChangesAsync();
                }
                else
                {
                    throw new InvalidOperationException($"Crew member {crew.Name} already has the role '{movieCrew.CrewRole}' in the movie '{movie.Title}'.");
                }
            }
            else
            {
                throw new NullReferenceException("Invalid crew or movie ID.");
            }
        }

        public async Task DeleteCrewAsync(Guid? crewId)
        {
            Crew? crew = await this.dbContext.Crew.FindAsync(crewId);

            if (crew != null)
            {
                this.dbContext.Crew.Remove(crew);
                await this.dbContext.SaveChangesAsync();
            }
            else
            {
                throw new NullReferenceException("Invalid crew ID.");
            }
        }

        public async Task DeleteMovieCrewAsync(Guid? crewId, Guid? movieId, string? role)
        {
            Crew? crew = await this.dbContext.Crew.FindAsync(crewId);
            Movie? movie = await this.dbContext.Movies.FindAsync(movieId);

            if (crew != null && movie != null)
            {
                var movieCrew = await this.dbContext.Movies_Crew.FirstOrDefaultAsync(mc => mc.CrewId == crew.Id && mc.MovieId == movie.Id && mc.CrewRole == role);
                if (movieCrew != null)
                {
                    this.dbContext.Movies_Crew.Remove(movieCrew);
                    await this.dbContext.SaveChangesAsync();
                }
                else
                {
                    throw new InvalidOperationException("Invalid movie crew relationship.");
                }
            }
            else
            {
                throw new NullReferenceException("Invalid crew or movie ID.");
            }
        }

        public async Task<CrewViewModel> EditCrewAsync(Guid? crewId)
        {
            Crew? crew = await this.dbContext.Crew.FindAsync(crewId);
            
            if(crew != null)
            {
                return new CrewViewModel
                {
                    Id = crew.Id,
                    Name = crew.Name ?? string.Empty,
                    Jobs = crew.Jobs,
                    ImageUrl = crew.ImageUrl
                };
            }
            else
            {
                throw new NullReferenceException("Invalid crew ID.");
            }
        }

        public async Task EditCrewAsync(CrewViewModel viewModel)
        {
            Crew? crew = await this.dbContext.Crew.FindAsync(viewModel.Id);

            if (crew != null)
            {
                crew.Name = viewModel.Name.Trim();
                crew.Jobs = viewModel.Jobs;
                crew.ImageUrl = viewModel.Image != null ? await this.images.UploadImageAsync(viewModel.Image, "crew", crew) : viewModel.ImageUrl;
                await this.dbContext.SaveChangesAsync();
            }
            else
            {
                throw new NullReferenceException("Invalid crew ID.");
            }
        }

        public async Task<IEnumerable<CrewViewModel>> GetAllCrewAsync(int page)
        {
            int totalItems = await this.dbContext.Crew.CountAsync();
            this.Pager = new Pager(totalItems, page);
            int skipItems = (page - 1) * this.Pager.PageSize;

            return await this.dbContext.Crew.OrderBy(c => c.Name).Skip(skipItems)
                .Take(this.Pager.PageSize).Select(crew => new CrewViewModel()
            {
                Id = crew.Id,
                Name = crew.Name ?? string.Empty,
                Jobs = crew.Jobs,
                ImageUrl = crew.ImageUrl
            }).ToListAsync();
        }

        public async Task<IEnumerable<CrewViewModel>> GetAllCrewInRoleAsync(string? role, int page)
        {
            int totalItems = await this.dbContext.Crew
                .Where(crew => crew.Jobs.Any(j => j.ToLower().Contains(role!.Trim().ToLower()))).CountAsync();
            this.Pager = new Pager(totalItems, page);
            int skipItems = (page - 1) * this.Pager.PageSize;

            return await this.dbContext.Crew.Where(crew => crew.Jobs.Any(j => j.ToLower().Contains(role!.Trim().ToLower())))
                .Skip(skipItems).Take(this.Pager.PageSize).OrderBy(c => c.Name).Select(crew => new CrewViewModel()
            {
                Id = crew.Id,
                Name = crew.Name ?? string.Empty,
                Jobs = crew.Jobs,
                ImageUrl = crew.ImageUrl
            }).ToListAsync();
        }

        //list of movies
        public async Task<IEnumerable<CrewMoviesViewModel>> GetAllCrewMoviesInRoleAsync(Guid? crewId, string? role)
        {
            Crew? crew = await this.dbContext.Crew.FindAsync(crewId);

            if(crew != null)
            {
                return await this.dbContext.Movies_Crew
                    .Where(mc => mc.CrewId == crew.Id && mc.CrewRole == role)
                    .OrderByDescending(mc => mc.Movie!.ReleaseDate)
                    .Select(mc => new CrewMoviesViewModel()
                    {
                        Role = mc.CrewRole ?? string.Empty,
                        MovieId = mc.MovieId,
                        MovieTitle = mc.Movie!.Title ?? string.Empty,
                        ThumbnailUrl = mc.Movie.PosterUrl ?? string.Empty,
                        Rating = mc.Movie.AverageRanting,
                        ReleaseDate = mc.Movie.ReleaseDate
                    }).ToListAsync();
            }
            else
            {
                throw new NullReferenceException("Invalid crew ID.");
            }
        }

        //list of crew
        public async Task<IEnumerable<CrewViewModel>> GetAllMovieCrewInRoleAsync(Guid? movieId, string? role)
        {
            Movie? movie = await this.dbContext.Movies.FindAsync(movieId);

            if (movie != null)
            {
                return await this.dbContext.Movies_Crew
                    .Where(mc => mc.MovieId == movie.Id && mc.CrewRole == role)
                    .OrderBy(mc => mc.Crew!.Name)
                    .Select(mc => new CrewViewModel()
                    {
                        Id = mc.CrewId,
                        Name = mc.Crew!.Name ?? string.Empty,
                        Jobs = mc.Crew.Jobs,
                        ImageUrl = mc.Crew.ImageUrl
                    }).ToListAsync();
            }
            else
            {
                throw new NullReferenceException("Invalid movie ID.");
            }
        }

        public async Task<IEnumerable<CrewViewModel>> GetAllMovieCrewAsync(Guid? movieId)
        {
            var roles = await this.dbContext.Movies_Crew.Where(mc => mc.MovieId == movieId)
                .Select(mc => mc.CrewRole).Distinct().ToListAsync();

            var result = new List<CrewViewModel>();

            foreach (var role in roles)
            {
                var crewMovies = await GetAllMovieCrewInRoleAsync(movieId, role);
                result.AddRange(crewMovies);
            }

            return result;
        }

        public async Task<CrewViewModel> GetCrewDataAsync(Guid? crewId)
        {
            Crew? crew = await this.dbContext.Crew.FindAsync(crewId);

            if (crew != null)
            {
                var movies = new List<CrewMoviesViewModel>();

                foreach (var job in crew.Jobs)
                {
                    var crewMovies = await GetAllCrewMoviesInRoleAsync(crew.Id, job);
                    movies.AddRange(crewMovies);
                }

                return new CrewViewModel()
                {
                    Id = crew.Id,
                    Name = crew.Name ?? string.Empty,
                    Jobs = crew.Jobs,
                    ImageUrl = crew.ImageUrl,
                    CrewMovies = movies
                };
            }
            else
            {
                throw new NullReferenceException("Invalid crew ID.");
            }
        }

        public async Task<CrewViewModel> GetCrewDataByNameAsync(string? crewName)
        {
            Crew? crew = await this.dbContext.Crew.FirstOrDefaultAsync(c => c.Name!.ToLower() == crewName!.Trim().ToLower());

            return crew != null ? await GetCrewDataAsync(crew.Id) : throw new NullReferenceException("Invalid crew name.");
        }
    }
}