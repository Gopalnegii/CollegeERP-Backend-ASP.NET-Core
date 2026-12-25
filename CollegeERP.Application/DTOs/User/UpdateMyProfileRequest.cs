using System.ComponentModel.DataAnnotations;

namespace CollegeERP.Application.DTOs.User
{
    public class UpdateMyProfileRequest
    {
        [Required]
        [EmailAddress(ErrorMessage = "Invalid Email Id")]
        [StringLength(50)]
        public string Email { get; set; } = null!;

        [Required]
        public string CurrentPassword { get; set; } = null!;
    }
}
