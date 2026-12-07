using System.ComponentModel.DataAnnotations;

namespace Give_aid.Models
{
    public class NGO
    {
        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage = "Please enter your name.")]
        [StringLength(150, ErrorMessage = "Name cannot exceed 150 characters.")]
        public string Company_Name { get; set; }

        [Required(ErrorMessage = "Please upload your document.")]
        public string Document { get; set; } 

        [Required]
        public string Status { get; set; } = "Pending"; 

    }
}
