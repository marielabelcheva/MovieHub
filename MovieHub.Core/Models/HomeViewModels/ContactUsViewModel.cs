using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace MovieHub.Core.Models.HomeViewModels
{
    public class ContactUsViewModel
    {
        [Required]
        public string? SenderName { get; set; }

        [Required]
        [EmailAddress]
        public string? From { get; set; }

        [Required]
        public string? Subject { get; set; }

        [Required]
        public string? Body { get; set; }
    }
}
