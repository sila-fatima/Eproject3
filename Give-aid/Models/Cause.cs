using System.ComponentModel.DataAnnotations;

namespace Give_aid.Models
{
    public class Cause
    {
        [Key]
        public int Id { get; set; }
        [Required(ErrorMessage = "Please enter the cause.")]
        public string Cause_Name {  get; set; }
        [Required(ErrorMessage = "Insert the Image.")]
        public string Image {  get; set; }
        public List<Donation> Donation {  get; set; }
    }
}
