using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Give_aid.Models
{
    public class Gallery
    {
       [Key]
       public int Id { get; set; }
        [Required(ErrorMessage = "Please upload an image.")]
       public string Image { get; set; }
       [Required]
       public int EventId { get; set; }

       [ForeignKey("EventId")]
       public EventNgo? Event { get; set; }
        }
}
