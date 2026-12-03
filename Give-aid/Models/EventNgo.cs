using System.ComponentModel.DataAnnotations;

namespace Give_aid.Models
{
    public class EventNgo
    {
        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage = "Please enter the event title.")]
        [StringLength(150, ErrorMessage = "Title cannot exceed 150 characters.")]
        public string Title { get; set; }

        [Required(ErrorMessage = "Please enter the event description.")]
        public string Description { get; set; }
        [Required(ErrorMessage = "Please enter the event address.")]
        public string Address{ get; set; }

        [Required(ErrorMessage = "Please select the event date and time.")]
        [DataType(DataType.DateTime)]
        public DateTime Date { get; set; }

        [Required(ErrorMessage = "Please upload an event image.")]
        public string Image { get; set; }
        [Required(ErrorMessage = "Please enter the seats for people.")]
        public int People { get; set; }
       
    }
}
