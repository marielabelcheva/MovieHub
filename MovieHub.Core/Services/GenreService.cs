using Microsoft.EntityFrameworkCore;
using MovieHub.Core.Contracts;
using MovieHub.Core.Models.CrewViewModels;
using MovieHub.Core.Models.GenreViewModels;
using MovieHub.Core.Models.MovieViewModels;
using MovieHub.Core.Models.Pagination;
using MovieHub.Infrastructure.Data;
using MovieHub.Infrastructure.Data.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace MovieHub.Core.Services
{
    public class GenreService(ApplicationDbContext dbContext) : IGenreService
    {
        private readonly ApplicationDbContext dbContext = dbContext;

        public Pager Pager { get; set; } = null!;

        public async Task AddGenreAsync(GenreViewModel viewModel)
        {
            Genre genre = new()
            {
                Id = Guid.NewGuid(),
                Name = viewModel.Name?.Trim(),
            };

            if (!await this.dbContext.Genres.AnyAsync(g => g.Name!.ToLower() == genre.Name!.ToLower()))
            {
                await this.dbContext.Genres.AddAsync(genre);
                await this.dbContext.SaveChangesAsync();
            }

            else
            {
                throw new InvalidOperationException($"Genre with name {genre.Name} already exists.");
            }
        }

        public async Task AddMovieGenreAsync(Guid? genreId, Guid? movieId)
        {
            Movie? movie = await this.dbContext.Movies.FindAsync(movieId);
            Genre? genre = await this.dbContext.Genres.FindAsync(genreId);

            if(movie != null && genre != null)
            {
                Movies_Genre movieGenre = new()
                {
                    MovieId = movie.Id,
                    GenreId = genre.Id
                };

                if (!await this.dbContext.Movies_Genres.AnyAsync(mg => mg.MovieId == movie.Id && mg.GenreId == genre.Id))
                {
                    await this.dbContext.Movies_Genres.AddAsync(movieGenre);
                    await this.dbContext.SaveChangesAsync();
                }
                else
                {
                    throw new InvalidOperationException($"Movie {movie.Title} already has genre {genre.Name}.");
                }
            }
            else
            {
                throw new NullReferenceException("Invalid movie or genre ID.");
            }
        }

        public async Task DeleteGenreAsync(Guid? genreId)
        {
            Genre? genre = await this.dbContext.Genres.FindAsync(genreId);   

            if (genre != null)
            {
                this.dbContext.Genres.Remove(genre);
                await this.dbContext.SaveChangesAsync();
            }
            else
            {
                throw new NullReferenceException("Invalid genre ID.");
            }
        }

        public async Task DeleteMovieGenreAsync(Guid? genreId, Guid? movieId)
        {
            Movie? movie = await this.dbContext.Movies.FindAsync(movieId);
            Genre? genre = await this.dbContext.Genres.FindAsync(genreId);

            if(movie != null && genre != null)
            {
                Movies_Genre? movieGenre = await this.dbContext.Movies_Genres.FirstOrDefaultAsync(mg => mg.MovieId == movie.Id && mg.GenreId == genre.Id);
                if (movieGenre != null)
                {
                    this.dbContext.Movies_Genres.Remove(movieGenre);
                    await this.dbContext.SaveChangesAsync();
                }
                else
                {
                    throw new InvalidOperationException("Invalid movie genre relationship.");
                }
            }
            else
            {
                throw new NullReferenceException("Invalid movie or genre ID.");
            }
        }

        public async Task<GenreViewModel> EditGenreAsync(Guid? genreId)
        {
            Genre? genre = await this.dbContext.Genres.FindAsync(genreId);

            if (genre != null)
            {
                return new GenreViewModel
                {
                    Id = genre.Id,
                    Name = genre.Name
                };
            }
            else
            {
                throw new NullReferenceException("Invalid genre ID.");
            }
        }

        public async Task EditGenreAsync(GenreViewModel viewModel)
        {
            Genre? genre = await this.dbContext.Genres.FindAsync(viewModel.Id);

            if (genre != null)
            {
                genre.Name = viewModel.Name?.Trim();
                await this.dbContext.SaveChangesAsync();
            }
            else
            {
                throw new NullReferenceException("Invalid genre ID.");
            }
        }

        public async Task<IEnumerable<GenreViewModel>> GetAllGenresAsync(int page)
        {
            int totalItems = await this.dbContext.Genres.CountAsync();
            this.Pager = new Pager(totalItems, page);
            int skipItems = (page - 1) * this.Pager.PageSize;

            return await this.dbContext.Genres.OrderBy(g => g.Name).Skip(skipItems).Take(this.Pager.PageSize)
                .Select(genre => new GenreViewModel()
            {
                Id = genre.Id,
                Name = genre.Name ?? string.Empty
            }).ToListAsync();
        }

        public async Task<IEnumerable<GenreViewModel>> GetAllGenresOfAMovieAsync(Guid? movieId)
        {
            Movie? movie = await this.dbContext.Movies.FindAsync(movieId);

            if (movie != null)
            {
                return await this.dbContext.Movies_Genres
                    .Where(mg => mg.MovieId == movie.Id)
                    .OrderBy(mg => mg.Genre!.Name)
                    .Select(mg => new GenreViewModel()
                    {
                        Id = mg.Genre!.Id,
                        Name = mg.Genre.Name ?? string.Empty
                    }).ToListAsync();
            }
            else
            {
                throw new NullReferenceException("Invalid movie ID.");
            }
        }

        public async Task<IEnumerable<MovieViewModel>> GetAllMoviesFromGenreAsync(Guid? genreId, int page)
        {
            Genre? genre = await this.dbContext.Genres.FindAsync(genreId);

            if (genre != null)
            {
                int totalItems = await this.dbContext.Movies_Genres.Where(mg => mg.GenreId == genre.Id).CountAsync();
                this.Pager = new Pager(totalItems, page);
                int skipItems = (page - 1) * this.Pager.PageSize;

                return await this.dbContext.Movies_Genres
                    .Where(mg => mg.GenreId == genre.Id).OrderByDescending(mg => mg.Movie!.ReleaseDate)
                    .Skip(skipItems).Take(this.Pager.PageSize)
                    .Select(mg => new MovieViewModel()
                    {
                        Id = mg.Movie!.Id,
                        Title = mg.Movie.Title ?? string.Empty,
                        ReleaseDate = mg.Movie.ReleaseDate,
                        ThumbnailUrl = mg.Movie.PosterUrl,
                        Rating = mg.Movie.AverageRanting
                    }).ToListAsync();
            }
            else
            {
                throw new NullReferenceException("Invalid genre ID.");
            }
        }

        public async Task<IEnumerable<MovieViewModel>> GetAllMoviesFromGenreAsync(string? genreName, int page)
        {
            Genre? genre = await this.dbContext.Genres.FirstOrDefaultAsync(g => g.Name!.ToLower() == genreName!.Trim().ToLower());

            return genre != null ? await GetAllMoviesFromGenreAsync(genre.Id, page): throw new NullReferenceException("Invalid genre name.");
        }
    }
}
