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

        public async Task<IEnumerable<MovieViewModel>> GetAllMoviesAsync(int page)
        {
            int totalItems = await this.dbContext.Movies.CountAsync();
            this.Pager = new Pager(totalItems, page, 12);
            int skipItems = (page - 1) * this.Pager.PageSize;

            return await this.dbContext.Movies.OrderByDescending(m => m.ReleaseDate)
                .Skip(skipItems).Take(this.Pager.PageSize).Select(m => new MovieViewModel
                {
                    Id = m.Id,
                    Title = m.Title,
                    ReleaseDate = m.ReleaseDate,
                    ThumbnailUrl = m.PosterUrl,
                    Rating = m.AverageRanting
                }).ToListAsync();
        }

        public async Task<IEnumerable<MovieViewModel>> GetAllMoviesByTitleAsync(string? title, int page)
        {
            int totalItems = await this.dbContext.Movies.Where(m => m.Title!.ToLower().Contains(title!.ToLower().Trim())).CountAsync();
            this.Pager = new Pager(totalItems, page, 12);
            int skipItems = (page - 1) * this.Pager.PageSize;

            return await this.dbContext.Movies.Where(m => m.Title!.ToLower().Contains(title!.ToLower().Trim()))
                .OrderByDescending(m => m.ReleaseDate).Skip(skipItems).Take(this.Pager.PageSize)
                .Select(m => new MovieViewModel
                {
                    Id = m.Id,
                    Title = m.Title,
                    ReleaseDate = m.ReleaseDate,
                    ThumbnailUrl = m.PosterUrl,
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
                    Images = movie.Images,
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

        public async Task<IEnumerable<MovieViewModel>> GetMoviesByCertificationAsync(string? certification, int page)
        {
            int totalItems = await this.dbContext.Movies
                .Where(m => m.Certification!.ToLower().Contains(certification!.ToLower().Trim())).CountAsync();
            this.Pager = new Pager(totalItems, page, 12);
            int skipItems = (page - 1) * this.Pager.PageSize;

            return await this.dbContext.Movies.Where(m => m.Certification!.ToLower().Contains(certification!.ToLower().Trim()))
                .OrderByDescending(m => m.ReleaseDate).Skip(skipItems).Take(this.Pager.PageSize)
                .Select(m => new MovieViewModel
                {
                    Id = m.Id,
                    Title = m.Title,
                    ReleaseDate = m.ReleaseDate,
                    ThumbnailUrl = m.PosterUrl,
                    Rating = m.AverageRanting
                }).ToListAsync();
        }

        public async Task<IEnumerable<MovieViewModel>> GetMoviesByCountryAsync(string? country, int page)
        {
            int totalItems = await this.dbContext.Movies
                .Where(m => m.Countries.Any(c => c.ToLower().Contains(country!.Trim().ToLower()))).CountAsync();
            this.Pager = new Pager(totalItems, page, 12);
            int skipItems = (page - 1) * this.Pager.PageSize;

            return await this.dbContext.Movies.Where(m => m.Countries.ToString()!.ToLower().Contains(country!.ToLower().Trim()))
                .OrderByDescending(m => m.ReleaseDate).Skip(skipItems).Take(this.Pager.PageSize)
                .Select(m => new MovieViewModel
                {
                    Id = m.Id,
                    Title = m.Title,
                    ReleaseDate = m.ReleaseDate,
                    ThumbnailUrl = m.PosterUrl,
                    Rating = m.AverageRanting
                }).ToListAsync();
        }

        public async Task<IEnumerable<MovieViewModel>> GetMoviesByDurationAsync(int? durationInMinutes, int page)
        {
            int totalItems = await this.dbContext.Movies.Where(m => m.DurationInMinutes == durationInMinutes).CountAsync();
            this.Pager = new Pager(totalItems, page, 12);
            int skipItems = (page - 1) * this.Pager.PageSize;

            return await this.dbContext.Movies.Where(m => m.DurationInMinutes == durationInMinutes)
                .OrderByDescending(m => m.ReleaseDate).Skip(skipItems).Take(this.Pager.PageSize)
                .Select(m => new MovieViewModel
                {
                    Id = m.Id,
                    Title = m.Title,
                    ReleaseDate = m.ReleaseDate,
                    ThumbnailUrl = m.PosterUrl,
                    Rating = m.AverageRanting
                }).ToListAsync();
        }

        public async Task<IEnumerable<MovieViewModel>> GetMoviesByLanguageAsync(string? language, int page)
        {
            int totalItems = await this.dbContext.Movies
                .Where(m => m.OriginalLanguage!.ToLower().Contains(language!.Trim().ToLower())).CountAsync();
            this.Pager = new Pager(totalItems, page, 12);
            int skipItems = (page - 1) * this.Pager.PageSize;

            return await this.dbContext.Movies.Where(m => m.OriginalLanguage!.ToLower().Contains(language!.Trim().ToLower()))
                .OrderByDescending(m => m.ReleaseDate).Skip(skipItems).Take(this.Pager.PageSize)
                .Select(m => new MovieViewModel
                {
                    Id = m.Id,
                    Title = m.Title,
                    ReleaseDate = m.ReleaseDate,
                    ThumbnailUrl = m.PosterUrl,
                    Rating = m.AverageRanting
                }).ToListAsync();
        }

        public async Task<IEnumerable<MovieViewModel>> GetMoviesByProductionCompanyAsync(string? productionCompany, int page)
        {
            int totalItems = await this.dbContext.Movies
                .Where(m => m.ProductionCompanies.Any(c => c.ToLower().Contains(productionCompany!.Trim().ToLower()))).CountAsync();
            this.Pager = new Pager(totalItems, page, 12);
            int skipItems = (page - 1) * this.Pager.PageSize;

            return await this.dbContext.Movies.Where(m => m.ProductionCompanies.Any(c => c.ToLower().Contains(productionCompany!.Trim().ToLower())))
                .OrderByDescending(m => m.ReleaseDate).Skip(skipItems).Take(this.Pager.PageSize)
                .Select(m => new MovieViewModel
                {
                    Id = m.Id,
                    Title = m.Title,
                    ReleaseDate = m.ReleaseDate,
                    ThumbnailUrl = m.PosterUrl,
                    Rating = m.AverageRanting
                }).ToListAsync();
        }

        public async Task<IEnumerable<MovieViewModel>> GetMoviesByRatingAsync(double? rating, int page)
        {
            int totalItems = await this.dbContext.Movies.Where(m => m.AverageRanting == rating).CountAsync();
            this.Pager = new Pager(totalItems, page, 12);
            int skipItems = (page - 1) * this.Pager.PageSize;

            return await this.dbContext.Movies.Where(m => m.AverageRanting == rating)
                .OrderByDescending(m => m.ReleaseDate).Skip(skipItems).Take(this.Pager.PageSize)
                .Select(m => new MovieViewModel
                {
                    Id = m.Id,
                    Title = m.Title,
                    ReleaseDate = m.ReleaseDate,
                    ThumbnailUrl = m.PosterUrl,
                    Rating = m.AverageRanting
                }).ToListAsync();
        }

        public async Task<IEnumerable<MovieViewModel>> GetMoviesByReleaseYearAsync(DateTime? releaseDate, int page)
        {
            int totalItems = await this.dbContext.Movies.Where(m => m.ReleaseDate == releaseDate).CountAsync();
            this.Pager = new Pager(totalItems, page, 12);
            int skipItems = (page - 1) * this.Pager.PageSize;

            return await this.dbContext.Movies.Where(m => m.ReleaseDate == releaseDate)
                .OrderByDescending(m => m.ReleaseDate).Skip(skipItems).Take(this.Pager.PageSize)
                .Select(m => new MovieViewModel
                {
                    Id = m.Id,
                    Title = m.Title,
                    ReleaseDate = m.ReleaseDate,
                    ThumbnailUrl = m.PosterUrl,
                    Rating = m.AverageRanting
                }).ToListAsync();
        }
    }
}
