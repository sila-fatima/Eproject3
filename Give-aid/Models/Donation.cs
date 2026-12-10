using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Give_aid.Models
{
    
    public class Donation
    {
        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage = "User is required.")]
        public int User_Id { get; set; }

        [ForeignKey(nameof(User_Id))]
        public User User { get; set; }

        [Required(ErrorMessage = "Please select a cause to donate to.")]
        public int Cause_Id { get; set; }

        [ForeignKey(nameof(Cause_Id))]
        public Cause Cause { get; set; }

        [Required(ErrorMessage = "Please enter the donation amount.")]
        [Range(1, long.MaxValue, ErrorMessage = "Amount must be greater than 0.")]
        public long Amount { get; set; }

        [Required(ErrorMessage = "Please enter your Account Number or Card Number.")]
        public string AccountOrCardNo { get; set; }

        [Required(ErrorMessage = "Please select a payment method.")]
        public string PaymentMethod { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}
