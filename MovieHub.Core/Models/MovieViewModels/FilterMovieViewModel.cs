using MovieHub.Core.Models.Pagination;
using System;
using System.Collections.Generic;
using System.Text;

namespace MovieHub.Core.Models.MovieViewModels
{
    public class FilterMovieViewModel : IBaseFilter
    {
        public string? Title { get; set; }
        public string? GenreId { get; set; }
        public string? RatingRange { get; set; }
        public int? Year { get; set; }
        public string? SortBy { get; set; }
    }
}
