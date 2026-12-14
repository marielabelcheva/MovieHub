using System;
using System.Collections.Generic;
using System.Text;

namespace MovieHub.Core.Models.MovieViewModels
{
    public class MovieIndexViewModel
    {
        public IEnumerable<MovieViewModel> Movies { get; set; } = [];
        public FilterMovieViewModel? Filters { get; set; }
    }
}
