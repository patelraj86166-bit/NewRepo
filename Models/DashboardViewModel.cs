using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Banking_Management_System.Models
{

    public class DashboardViewModel
    {
       
        [Key]
        public int Id { get; set; }
        public string Name { get; set; }
        public string Email { get; set; }
        public decimal TotalBalance { get; set; }
        public int TotalAccounts { get; set; }
        public int TodayTransactions { get; set; }      

        public List<RecentItem> RecentTransactions { get; set; } = new();
        [NotMapped]
        public List<Transaction> TodayTransctionList { get; internal set; } 
       public DashboardViewModel()
        {
            RecentTransactions = new List<RecentItem>(); 
        }

        public List<string> WeeklyLabels { get; set; } = new();
        public List<decimal> DepositSeries { get; set; } = new();
        public List<decimal> WithdrawSeries { get; set; } = new();

    }
}

