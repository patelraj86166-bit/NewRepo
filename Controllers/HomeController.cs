using System.Diagnostics;
using Banking_Management_System.Data;
using Banking_Management_System.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace Banking_Management_System.Controllers
{
    public class HomeController : Controller
    {
       
        private ApplicationDbContext _context;

        public HomeController(ApplicationDbContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            return View();
        }
        public IActionResult Privacy()
        {
            return View();
        }
        public IActionResult Dashboard()
        {
            var transactions = _context.transaction.ToList();

            DashboardViewModel dash = new DashboardViewModel
            {
                TotalBalance = transactions
                                .OrderByDescending(t => t.Id)  //OrderByDescending - latest transaction first.
                                .Select(t => t.BalanceAfter)
                                .FirstOrDefault(),
                TodayTransactions = transactions
                                    .Count(t => t.Date.Date == DateTime.Today),
                RecentTransactions = transactions
                                    .OrderByDescending(t => t.Date)
                                    .Take(5)
                                    .Select(t => new RecentItem
                                    {
                                        Type = t.Type == "Credit" ? "Deposit" : "Withdraw",
                                        Amount = t.Amount,
                                        Date = t.Date
                                    })
                                    .ToList(),
            };
            return View(dash);
        }
        public IActionResult TodayTransctionList()
        {
            var today = DateTime.Today;

            var list = _context.transaction
                               .Where(t => t.Date.Date == today)
                               .ToList();

            return View(list);
        }
        public IActionResult TotalAccounts()
        {
            int totalAccounts = _context.user.Count();
            return View(totalAccounts);
        }
        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}