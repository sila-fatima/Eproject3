using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Give_aid.Models
{
    public class Volunteer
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
        
        public string Status { get; set; }

        [Required(ErrorMessage = "Please select an event.")]
        public int Event_Id { get; set; }

        [ForeignKey(nameof(Event_Id))]
        public EventNgo? Event { get; set; }
    }
}
