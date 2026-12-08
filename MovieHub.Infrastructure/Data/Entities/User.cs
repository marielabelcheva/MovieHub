using Microsoft.AspNetCore.Identity;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;
using static MovieHub.Infrastructure.Data.Constants.EntityConstraints.ImageConstraints;
using static MovieHub.Infrastructure.Data.Constants.EntityConstraints.UserConstraints;



namespace MovieHub.Infrastructure.Data.Entities
{
    public class User : IdentityUser
    {
        [Required]
        [StringLength(NameMaxLength, MinimumLength = NameMinLength)]
        public string? FirstName { get; set; }

        [Required]
        [StringLength(NameMaxLength, MinimumLength = NameMinLength)]
        public string? LastName { get; set; }

        [MaxLength(URLMaxLength)]
        public string? ProfilePictureUrl { get; set; }

        public ICollection<Watched_Movies> WatchedMovies { get; set; } = new HashSet<Watched_Movies>();
        public ICollection<Review> Reviews { get; set; } = new HashSet<Review>();
    }
}
