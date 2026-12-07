using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;

namespace Give_aid.Models
{
    [Index(nameof(Email), IsUnique = true)]
    [Index(nameof(Contact), IsUnique = true)]
    public class User
    {
        [Key]
       
        public int Id { get; set; }

        [Required(ErrorMessage = "Please enter your full name.")]
        [StringLength(100, ErrorMessage = "Name cannot exceed 100 characters.")]
        public string Name { get; set; }

        [Required(ErrorMessage = "Please enter your email address.")]
        [EmailAddress(ErrorMessage = "Please enter a valid email address.")]
        public string Email { get; set; }

        [Required(ErrorMessage = "Please enter your Contact.")]
        [MinLength(11)]

        public string Contact { get; set; }

        [Required]
        public string UserRole {  get; set; }

        [Required(ErrorMessage = "Please enter a password.")]
        [MinLength(6, ErrorMessage = "Password must be at least 6 characters long.")]
        public string Password { get; set; }

        public List<Donation>? Donation { get; set; }
    }
}
