using System.ComponentModel.DataAnnotations;

namespace Banking_Management_System.Models
{
    public class BillPayment
    {
        [Key]
        public int Id { get; set; }
        public string BillType { get; set; }
        public string ConsumerNumber { get; set; }
        public decimal Amount { get; set; }
        public DateTime DueDate { get; set; }
    }
}
