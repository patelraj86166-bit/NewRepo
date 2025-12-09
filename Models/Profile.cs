using System.ComponentModel.DataAnnotations;

namespace Banking_Management_System.Models
{
    public class Profile
    {
        [Key]
        public int UserId { get; set; }
        public string Name { get; set; }
        public string Email { get; set; }
        public string Phone { get; set; }
        public string UpiId { get; set; }
    }
}
