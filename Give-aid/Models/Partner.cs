using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;

namespace Give_aid.Models
{
    [Index(nameof(Email), IsUnique = true)]
    [Index(nameof(Contact), IsUnique = true)]
    public class Partner
    {
        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage = "Please enter your name.")]
        [StringLength(150, ErrorMessage = "Name cannot exceed 150 characters.")]
        public string Name { get; set; }

        [Required(ErrorMessage = "Please enter your email address.")]
        [EmailAddress(ErrorMessage = "Please enter a valid email address.")]
        public string Email { get; set; }

        [Required(ErrorMessage = "Please enter your contact number.")]
        [MinLength(11, ErrorMessage = "Contact number must be at least 11 digits.")]
        public string Contact { get; set; }

        [Required(ErrorMessage = "Please upload your Picture.")]
        public string Picture { get; set; }
        [Required(ErrorMessage = "Please upload your Nic.")]
        public string Nic { get; set; }
        [Required(ErrorMessage = "Please upload your Income-Certificate")]
        public string Document { get; set; }
        [Required]
        public string Status { get; set; } = "Pending";

        [Required]
        public DateTime Date { get; set; } = DateTime.UtcNow;
    }
}
