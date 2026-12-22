using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using MovieHub.Core.Contracts;
using MovieHub.Core.Models.MovieViewModels;
using MovieHub.Core.Models.Pagination;
using MovieHub.Infrastructure.Data;
using MovieHub.Infrastructure.Data.Entities;
using System;
using System.Collections.Generic;
using System.Diagnostics.Metrics;
using System.Text;

namespace MovieHub.Core.Services
{
    public class MovieService(ApplicationDbContext dbContext, IImageService imageService,
        ICrewService crewService, IGenreService genreService, IReviewService reviewService) : IMovieService
    {
        private readonly ApplicationDbContext dbContext = dbContext;
        private readonly IImageService images = imageService;
        private readonly ICrewService crewService = crewService;
        private readonly IGenreService genreService = genreService;
        private readonly IReviewService reviewService = reviewService;

        public Pager Pager { get; set; } = null!;

        private async Task<ICollection<Image>> AddImageCollectionToMovieAsync(Movie movie, IEnumerable<IFormFile>? imageFiles)
        {
            if (imageFiles != null && imageFiles.Any())
            {
                foreach (var imageFile in imageFiles)
                {
                    movie.Images.Add(await this.images.UploadImageAsync(imageFile, "movies", movie.Id));
                }
            }
            else { movie.Images = new HashSet<Image>(); }

            return movie.Images;
        }

        public async Task AddMovieAsync(MovieDataViewModel viewModel)
        {
            Movie movie = new()
            {
                Id = Guid.NewGuid(),
                Title = viewModel.Title?.Trim(),
                ReleaseDate = viewModel.ReleaseDate,
                Tagline = viewModel.Tagline?.Trim(),
                Description = viewModel.Description?.Trim(),
                PosterUrl = viewModel.PosterUrl?.Trim(),
                Certification = viewModel.Certification?.Trim(),
                DurationInMinutes = viewModel.Duration,
                OriginalLanguage = viewModel.OriginalLanguage?.Trim(),
                Countries = viewModel.Countries,
                ProductionCompanies = viewModel.ProductionCompanies,
                AverageRanting = viewModel.Rating,
                Votes = viewModel.Votes
            };
            
            if(!await this.dbContext.Movies.AnyAsync(m => m.Title!.ToLower() == movie.Title!.ToLower()))
            {
                movie.Images = await this.AddImageCollectionToMovieAsync(movie, viewModel.ImageFiles);

                await this.dbContext.Movies.AddAsync(movie);
                await this.dbContext.SaveChangesAsync();
            }
            else
            {
                throw new InvalidOperationException($"Movie with title {movie.Title} already exists.");
            }
        }

        public async Task DeleteMovieAsync(Guid? movieId)
        {
            Movie? movie = await this.dbContext.Movies.FindAsync(movieId);

            if (movie != null)
            {
                this.dbContext.Movies.Remove(movie);
                await this.dbContext.SaveChangesAsync();
            }
            else
            {
                throw new InvalidOperationException($"Movie with ID {movieId} does not exist.");
            }
        }

        public async Task<EditMovieViewModel> EditMovieAsync(Guid? movieId)
        {
            Movie? movie = await this.dbContext.Movies.FindAsync(movieId);

            if (movie != null)
            {
                return new EditMovieViewModel
                {
                    Id = movie.Id,
                    ReleaseDate = movie.ReleaseDate,
                    Tagline = movie.Tagline,
                    Description = movie.Description,
                    PosterUrl = movie.PosterUrl,
                    Certification = movie.Certification
                };
            }
            else
            {
                throw new InvalidOperationException($"Movie with ID {movieId} does not exist.");
            }
        }

        public async Task EditMovieAsync(EditMovieViewModel viewModel)
        {
            Movie? movie = await this.dbContext.Movies.FindAsync(viewModel.Id);

            if (movie != null)
            {
                movie.ReleaseDate = viewModel.ReleaseDate;
                movie.Tagline = viewModel.Tagline;
                movie.Description = viewModel.Description;
                movie.PosterUrl = viewModel.PosterUrl;
                movie.Certification = viewModel.Certification;
                movie.Images = await this.AddImageCollectionToMovieAsync(movie, viewModel.Images);

                await this.dbContext.SaveChangesAsync();
            }
            else
            {
                throw new InvalidOperationException($"Movie with ID {viewModel.Id} does not exist.");
            }
        }

        public async Task<IEnumerable<MovieViewModel>> GetByFiltersAsync(FilterMovieViewModel? filters, int page)
        {
            var query = this.dbContext.Movies.AsNoTracking().AsQueryable();

            if (!string.IsNullOrWhiteSpace(filters!.Title))
            {
                var term = filters.Title.Trim();
                query = query.Where(movie => movie.Title!.Contains(term));
            }

            if (filters.GenreId != null)
            {
                query = query.Where(m => m.Genres.Any(g => g.Genre!.Id.ToString() == filters.GenreId));
            }

            if (!string.IsNullOrWhiteSpace(filters.RatingRange))
            {
                query = filters.RatingRange switch
                {
                    "8-10" => query.Where(m => m.AverageRanting >= 8.0 && m.AverageRanting <= 10.0),
                    "6-8" => query.Where(m => m.AverageRanting >= 6.0 && m.AverageRanting < 8.0),
                    "4-6" => query.Where(m => m.AverageRanting >= 4.0 && m.AverageRanting < 6.0),
                    "2-4" => query.Where(m => m.AverageRanting >= 2.0 && m.AverageRanting < 4.0),
                    "0-2" => query.Where(m => m.AverageRanting < 2.0),
                    _ => query
                };
            }
            if (filters.Year.HasValue)
            {
                query = query.Where(m => m.ReleaseDate.Year == filters.Year.Value);
            }

            query = filters.SortBy switch
            {
                "rating_asc" => query.OrderBy(m => m.AverageRanting),
                "date_desc" => query.OrderByDescending(m => m.ReleaseDate),
                "date_asc" => query.OrderBy(m => m.ReleaseDate),
                "title_asc" => query.OrderBy(m => m.Title),
                _ => query.OrderByDescending(m => m.AverageRanting)
            };

            int totalItems = await query.CountAsync();
            this.Pager = new Pager(totalItems, page, 12);
            int skipItems = (page - 1) * this.Pager.PageSize;
            this.Pager.Filter = filters;

            return await query.Skip(skipItems).Take(this.Pager.PageSize).Select(m => new MovieViewModel
            {
                Id = m.Id,
                Title = m.Title,
                ThumbnailUrl = m.PosterUrl,
                ReleaseDate = m.ReleaseDate,
                Rating = m.AverageRanting
            }).ToListAsync();
        }

        public async Task<MovieDataViewModel> GetMovieDataAsync(Guid? movieId)
        {
            Movie? movie = await this.dbContext.Movies.FindAsync(movieId);

            if (movie != null)
            {
                return new MovieDataViewModel
                {
                    Id = movie.Id,
                    Title = movie.Title,
                    ReleaseDate = movie.ReleaseDate,
                    Tagline = movie.Tagline,
                    Description = movie.Description,
                    PosterUrl = movie.PosterUrl,
                    Certification = movie.Certification,
                    Duration = movie.DurationInMinutes,
                    OriginalLanguage = movie.OriginalLanguage,
                    Countries = movie.Countries,
                    ProductionCompanies = movie.ProductionCompanies,
                    Rating = movie.AverageRanting,
                    Votes = movie.Votes,
                    Images = await this.dbContext.Images.Where(i => i.MovieId == movie.Id).ToListAsync(),
                    Crew = await this.crewService.GetAllMovieCrewAsync(movie.Id),
                    Genres = await this.genreService.GetAllGenresOfAMovieAsync(movie.Id),
                    Reviews = await this.reviewService.GetAllReviewsOfAMovieAsync(movie.Id)
                };
            }
            else
            {
                throw new InvalidOperationException($"Movie with ID {movieId} does not exist.");
            }
        }

        public async Task DeleteMovieFromWatchedAsync(Guid? movieId, string? userId)
        {
            var movie = await this.dbContext.Watched_Movies.FindAsync(movieId, userId);

            if (movie != null)
            {
                this.dbContext.Watched_Movies.Remove(movie);
                await this.dbContext.SaveChangesAsync();
            }
            else { throw new NullReferenceException("Invalid Movie User relationship!"); }
        }

        public async Task<IEnumerable<MovieViewModel>> GetWatchedListAsync(int page, Guid? userId)
        {
            User? user = await this.dbContext.Users.FindAsync(userId);

            if (user != null)
            {
                int totalItems = await this.dbContext.Watched_Movies.Where(u => u.UserId == user.Id).CountAsync();
                this.Pager = new Pager(totalItems, page);
                int skipItems = (page - 1) * this.Pager.PageSize;

                return await this.dbContext.Watched_Movies.Where(u => u.UserId == user.Id)
                    .Skip(skipItems).Take(this.Pager.PageSize)
                    .Select(movie => new MovieViewModel()
                    {
                        Id = movie.MovieId,
                        Title = movie.Movie!.Title,
                        Rating = movie.Movie.AverageRanting,
                        ThumbnailUrl = movie.Movie.PosterUrl,
                        ReleaseDate = movie.Movie.ReleaseDate
                    }).ToListAsync();
            }

            throw new NullReferenceException("Invalid user ID");
        }

        public async Task MarkMovieAsWatchedAsync(Guid? movieId, string? userId)
        {
            var movie = await this.dbContext.Movies.FindAsync(movieId);
            User? user = await this.dbContext.Users.FindAsync(userId);

            if (movie != null && user != null)
            {
                await this.dbContext.Watched_Movies.AddAsync(new()
                {
                    Movie = movie,
                    User = user
                });
                await this.dbContext.SaveChangesAsync();
            }
            else { throw new NullReferenceException("Invalid Movie or User ID!"); }
        }
    }
}
