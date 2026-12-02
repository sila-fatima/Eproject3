using System.ComponentModel.DataAnnotations;

namespace Give_aid.Models
{
    public class Event
    {
        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage = "Please enter the event title.")]
        [StringLength(150, ErrorMessage = "Title cannot exceed 150 characters.")]
        public string Title { get; set; }

        [Required(ErrorMessage = "Please enter the event description.")]
        public string Description { get; set; }

        [Required(ErrorMessage = "Please select the event date.")]
        [DataType(DataType.Date)]
        public DateTime Date { get; set; }

        [Required(ErrorMessage = "Please upload an event image.")]
        public string Image { get; set; }
    }
}
