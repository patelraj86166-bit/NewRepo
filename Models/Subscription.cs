using System.ComponentModel.DataAnnotations;

namespace Banking_Management_System.Models
{
    public class Subscription
    {
        [Key]
        public int Id { get; set; }
        public string PlanName { get; set; }
        public string Price { get; set; }
    }
}
