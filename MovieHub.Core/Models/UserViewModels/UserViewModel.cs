using Microsoft.AspNetCore.Http;
using System.ComponentModel.DataAnnotations;
using static MovieHub.Infrastructure.Data.Constants.EntityConstraints.UserConstraints;

namespace MovieHub.Core.Models.UserViewModels
{
    public class UserViewModel
    {
        public string? Id { get; set; }

        public string? UserName { get; set; }

        [Required]
        [StringLength(NameMaxLength, MinimumLength = NameMinLength)]
        public string? FirstName { get; set; }

        [Required]
        [StringLength(NameMaxLength, MinimumLength = NameMinLength)]
        public string? LastName { get; set; }

        [Required]
        [EmailAddress]
        [StringLength(EmailMaxLength, MinimumLength = EmailMinLength)]
        public string? Email { get; set; }

        public string? ProfilePictureURL { get; set; }

        public IFormFile? ProfilePicture { get; set; }
    }
}
