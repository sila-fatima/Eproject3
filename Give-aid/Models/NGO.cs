using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;

namespace Give_aid.Models
{
    [Index(nameof(Company_Name), IsUnique = true)]
    [Index(nameof(Company_Email), IsUnique = true)]
    [Index(nameof(Company_Contact), IsUnique = true)]
    public class NGO
    {
        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage = "Please enter your name.")]
        [StringLength(150, ErrorMessage = "Name cannot exceed 150 characters.")]
        public string Company_Name { get; set; }
        [Required(ErrorMessage = "Please enter Company email address.")]
        [EmailAddress(ErrorMessage = "Please enter a valid email address.")]
        public string Company_Email { get; set; }

        [Required(ErrorMessage = "Please enter Company contact number.")]
        [MinLength(11, ErrorMessage = "Contact number must be at least 11 digits.")]
        public string Company_Contact { get; set; }
        [Required(ErrorMessage = "Please enter Company Address.")]
        [MinLength(11, ErrorMessage = "Contact number must be at least 11 digits.")]
        public string Company_Address { get; set; }

        [Required(ErrorMessage = "Please upload your document.")]
        public string Document { get; set; } 

        [Required]
        public string Status { get; set; } = "Pending"; 

    }
}
