using System.ComponentModel.DataAnnotations;

namespace Banking_Management_System.Models
{
    public class Login
    {
        [Key]
        public string UserName { get; set; }
        public string Password { get; set; }
    }
}
