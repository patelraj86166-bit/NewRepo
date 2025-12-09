    using System.ComponentModel.DataAnnotations;

    namespace Banking_Management_System.Models
    {
        public class RecentItem
        {
            [Key]
            public int Id { get; set; }
            public string Type { get; set; }    // Deposit / Withdraw
            public decimal Amount { get; set; }
            public DateTime Date { get; set; }
        }
    }
