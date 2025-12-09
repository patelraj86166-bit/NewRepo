using System.ComponentModel.DataAnnotations;

namespace Banking_Management_System.Models
{
    public class MobileRecharge
    {
        [Key]
        public int Id { get; set; }
        [Required]
        public string Operator { get; set; }
        [Required]
        public string PhoneNumber { get; set; }
        public string Plan { get; set; }
    }
}
