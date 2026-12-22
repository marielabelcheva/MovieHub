using static MovieHub.Infrastructure.Data.Constants.EntityConstraints.UserConstraints;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace MovieHub.Core.Models.AccountViewModels
{
    public class ChangePassViewModelcs
    {
        [Required]
        [DataType(DataType.Password)]
        public string? OldPassword { get; set; }

        [Required]
        [StringLength(UserNameMaxLength, MinimumLength = UserNameMinLength, ErrorMessage = "Password must be between 5 and 20 characters.")]
        [DataType(DataType.Password)]
        [RegularExpression(@"^(?=.*[a-z])(?=.*[A-Z])(?=.*\d)(?=.*[^a-zA-Z\d]).+$", ErrorMessage = "Password must contain at least one " +
            "uppercase letter, one lowercase letter, one digit, and one special character.")]
        public string? NewPassword { get; set; }

        [Required]
        [Compare(nameof(NewPassword), ErrorMessage = "Passwords do not match.")]
        [DataType(DataType.Password)]
        public string? NewPasswordConfirm { get; set; }
    }
}
