using System.ComponentModel.DataAnnotations;

namespace Give_aid.Models
{
    public class AboutUs
    {
        [Key] 
        public int Id { get; set; }

        [Required(ErrorMessage = "Please Enter Title.")]
        public string Category {  get; set; }

        [Required(ErrorMessage = "Please Enter Detail.")]
        public string Detail {  get; set; }


    }
}
