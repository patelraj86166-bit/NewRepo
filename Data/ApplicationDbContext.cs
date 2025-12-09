using Banking_Management_System.Models;
using Microsoft.EntityFrameworkCore;

namespace Banking_Management_System.Data
{
    public class ApplicationDbContext :DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
        {
        }
        public DbSet<Users> user { get; set; }
        public DbSet<RecentItem> recentItems { get; set; }
        public DbSet<DashboardViewModel> dashboardViews { get; set; }
        public DbSet<Profile> profile { get; set; }
        public DbSet<Transaction> transaction { get; set; }
        public DbSet<MobileRecharge> mobilerecharge { get; set; }
        public DbSet<BillPayment> billpayment { get; set; }
        public DbSet<ProfileSetting> profilesetting { get; set; }
        public DbSet<Subscription> subscription { get; set; }

    }
    
}
