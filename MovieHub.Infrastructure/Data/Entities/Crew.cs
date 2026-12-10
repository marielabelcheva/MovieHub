using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;
using static MovieHub.Infrastructure.Data.Constants.EntityConstraints.CrewConstraints;
using static MovieHub.Infrastructure.Data.Constants.EntityConstraints.ImageConstraints;

namespace MovieHub.Infrastructure.Data.Entities
{
    public class Crew
    {
        [Key]
        public Guid? Id { get; set; }

        [Required]
        [MaxLength (NameMaxLength)]
        public string? Name { get; set; }

        [Required]
        public List<string> Jobs { get; set; } = [];

        [MaxLength(URLMaxLength)]
        public string? ImageUrl { get; set; }

        public ICollection<Movies_Crew> Movies { get; set; } = [];
    }
}
