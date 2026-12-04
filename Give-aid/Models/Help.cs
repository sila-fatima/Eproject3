using System.ComponentModel.DataAnnotations;

namespace Give_aid.Models
{
    public class Help
    {
        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage = "Please enter your name.")]
        [StringLength(100, ErrorMessage = "Name cannot exceed 100 characters.")]
        public string Name { get; set; }

        [Required(ErrorMessage = "Please enter your email address.")]
        [EmailAddress(ErrorMessage = "Please enter a valid email address.")]
        public string Email { get; set; }

        [Required(ErrorMessage = "Please enter your Contact.")]
        [MinLength(11)]
        public string Contact { get; set; }

        [Required(ErrorMessage = "Please enter your message.")]
        public string Message { get; set; }
        public bool IsAnswered { get; set; } = false;
    }
}
