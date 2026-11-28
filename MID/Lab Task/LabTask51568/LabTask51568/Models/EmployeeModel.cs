using System.ComponentModel.DataAnnotations;
namespace LabTask51568.Models
{
    public class EmployeeModel
    {
        [Display(Name = "Full Name")]
        [Required(ErrorMessage = "Full Name is required.")]
        [MinLength(3, ErrorMessage = "Full Name must be at least 3 characters.")]
        [MaxLength(40, ErrorMessage = "Full Name cannot exceed 40 characters.")]
        public string fullName { get; set; } = string.Empty;

        [Display(Name = "Email Address")]
        [Required(ErrorMessage = "Email Address is required.")]
        [EmailAddress(ErrorMessage = "Please enter a valid email address.")]
        public string email { get; set; } = string.Empty;

        [Display(Name = "Salary")]
        [Required(ErrorMessage = "Salary is required.")]
        [Range(15000, 500000, ErrorMessage = "Salary must be between 15,000 and 500,000.")]
        public double? salary { get; set; }
    }
}
