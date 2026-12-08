using Microsoft.AspNetCore.Identity;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;
using static MovieHub.Infrastructure.Data.Constants.EntityConstraints.ImageConstraints;


namespace MovieHub.Infrastructure.Data.Entities
{
    internal class User : IdentityUser
    {

        [MaxLength(URLMaxLength)]
        public string? ProfilePictureUrl { get; set; }

        public ICollection<Watched_Movies> WatchedMovies { get; set; } = new HashSet<Watched_Movies>();
        public ICollection<Review> Reviews { get; set; } = new HashSet<Review>();
    }
}
