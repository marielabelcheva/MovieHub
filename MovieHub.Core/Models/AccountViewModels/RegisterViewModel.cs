using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;
using static MovieHub.Infrastructure.Data.Constants.EntityConstraints.UserConstraints;

namespace MovieHub.Core.Models.AccountViewModels
{
    public class RegisterViewModel
    {
        [Required]
        [StringLength(UserNameMaxLength, MinimumLength = UserNameMinLength, ErrorMessage = "Username must be between 5 and 20 characters.")]
        public string? UserName { get; set; }

        [Required]
        [StringLength(NameMaxLength, MinimumLength = NameMinLength, ErrorMessage = "Name must be between 2 and 30 characters.")]
        [RegularExpression(@"^[a-zA-Z]+(\.?[ '-][a-zA-Z]+)*\.?$", ErrorMessage = "Name must contain only letters," +
            " spaces, hyphens, apostrophes, or periods.")]
        public string? FirstName { get; set; }

        [Required]
        [StringLength(NameMaxLength, MinimumLength = NameMinLength, ErrorMessage = "Name must be between 2 and 30 characters.")]
        [RegularExpression(@"^[a-zA-Z]+(\.?[ '-][a-zA-Z]+)*\.?$", ErrorMessage = "Name must contain only letters," +
            " spaces, hyphens, apostrophes, or periods.")]
        public string? LastName { get; set; }

        [Required]
        [EmailAddress]
        [StringLength(EmailMaxLength, MinimumLength = EmailMinLength, ErrorMessage = "Name must be between 10 and 60 characters.")]
        public string? Email { get; set; }

        [Required]
        [StringLength(UserNameMaxLength, MinimumLength = UserNameMinLength, ErrorMessage = "Password must be between 5 and 20 characters.")]
        [DataType(DataType.Password)]
        [RegularExpression(@"^(?=.*[a-z])(?=.*[A-Z])(?=.*\d)(?=.*[^a-zA-Z\d]).+$",ErrorMessage = "Password must contain at least one " +
            "uppercase letter, one lowercase letter, one digit, and one special character.")]
        public string? Password { get; set; }

        [Required]
        [Compare(nameof(Password), ErrorMessage = "Passwords do not match.")]
        [DataType(DataType.Password)]
        public string? ConfirmPassword { get; set; }

        public IFormFile? ProfilePicture { get; set; }

    }
}
