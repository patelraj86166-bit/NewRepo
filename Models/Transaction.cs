using Microsoft.EntityFrameworkCore.Metadata.Internal;
using System.Threading;

namespace Banking_Management_System.Models
{
    public class Transaction
    {
        public int Id { get; set; }
        public decimal Amount { get; set; }
        public string Type { get; set; } //Saving ,Current ,Imps
        public DateTime Date { get; set; }
        public decimal BalanceAfter{ get; set; }
}
}
