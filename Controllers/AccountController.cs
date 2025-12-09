using System.Reflection.Metadata.Ecma335;
using Banking_Management_System.Data;
using Banking_Management_System.Models;
using Microsoft.AspNetCore.Mvc;

namespace Banking_Management_System.Controllers
{
    public class AccountController : Controller
    {
        private ApplicationDbContext _context;
        public AccountController(ApplicationDbContext context)
        {
            _context = context;

        }
        [HttpGet]
        public IActionResult Register()
        {
            return View();
        }
        [HttpPost]
        public IActionResult Register(Users user)
        {
            if (ModelState.IsValid)
            {
                user.AccountType = "User";
                _context.user.Add(user);
                _context.SaveChanges();
                TempData["Success Message"] = "Register successfull!";
                return RedirectToAction("Login");
            }
            return View(user);
        }
        [HttpGet]
        public IActionResult Login()
        {
            return View();
        }
        [HttpPost]
        public IActionResult Login(string username, string password)
        {
            var user = _context.user.FirstOrDefault(u => u.UserName == username && u.Password == password);
            if (user != null)
            {
                HttpContext.Session.SetInt32("UserId", user.UserId);
                ViewBag.Error = "Login successfull";
                return RedirectToAction("Dashboard", "Home");
            }
            else
            {
                ViewBag.Error = "Invalid username or password";
                return RedirectToAction("Register");
            }
        }
        [HttpGet]
        public IActionResult Dashboard()
        {
            return View();
        }
        [HttpGet]
        public IActionResult MobileRecharge()
        {
            return View();
        }
        [HttpPost]
        public IActionResult MobileRecharge(MobileRecharge mobilerecharge)
        {
            if (ModelState.IsValid)
            {
                _context.mobilerecharge.Add(mobilerecharge);
                _context.SaveChanges();
                TempData["Message"] = $"Mobile Recharge of {mobilerecharge.Plan} for {mobilerecharge.PhoneNumber} successful!";
                return RedirectToAction("Payment");
            }
            return View(mobilerecharge);
        }
        [HttpGet]
        public IActionResult BillPayment()
        {
            return View();
        }
        [HttpPost]
        public IActionResult BillPayment(BillPayment billpayment)
        {
            if (ModelState.IsValid)
            {
                _context.billpayment.Add(billpayment);
                _context.SaveChanges();
                TempData["Message"] = $"Bill Payment of {billpayment.Amount} for {billpayment.BillType} successful!";
                return RedirectToAction("Payment");
            }
            return View(billpayment);
        }
        [HttpGet]
        public IActionResult Subscription()
        {
            return View();
        }
        [HttpPost]
        public IActionResult Subscription(Subscription subscription)
        {
            if (ModelState.IsValid)
            {
                _context.subscription.Add(subscription);
                _context.SaveChanges();
                TempData["PlanName"] = subscription.PlanName;
                TempData["Price"] = subscription.Price;

                return RedirectToAction("Payment");
            }
            return View(subscription);
        }
        [HttpGet]
        public IActionResult ProfileSetting()
        {
            return View();
        }
        [HttpPost]
        public IActionResult ProfileSetting(ProfileSetting profilesetting)
        {
            if (!ModelState.IsValid)
                return View(profilesetting);

            var userId = HttpContext.Session.GetInt32("UserId");
            var user = _context.profilesetting.FirstOrDefault(x => x.UserId == userId);

            if (user == null)
                return View(profilesetting);

            user.FullName = profilesetting.FullName;
            user.Email = profilesetting.Email;
            user.PhoneNumber = profilesetting.PhoneNumber;
            user.DateOfBirth = profilesetting.DateOfBirth;
            user.Address = profilesetting.Address;

            if (!string.IsNullOrEmpty(profilesetting.NewPassword))
            {
                if (profilesetting.NewPassword != profilesetting.ConfirmPassword)
                {
                    ModelState.AddModelError("", "Password not match.");
                    return View(profilesetting);
                }

                user.CurrentPassword = profilesetting.NewPassword;
            }
            _context.SaveChanges();

            TempData["Message"] = "Profile updated!";
            return RedirectToAction("ProfileSetting");
        }
        [HttpGet]
        public IActionResult DepositeAdd()
        {
            return View();
        }
        [HttpPost]
        public IActionResult DepositAdd(Transaction transaction)
        {
            if (ModelState.IsValid)
            {
                transaction.Type = "Credit";
                transaction.Date = DateTime.Now;

                var lastbalance = _context.transaction.OrderByDescending(t => t.Id).Select(t => t.BalanceAfter).FirstOrDefault();
                transaction.BalanceAfter = lastbalance + transaction.Amount;

                _context.transaction.Add(transaction);
                _context.SaveChanges();
                return RedirectToAction("DepositList");
            }
            return View(transaction);
        }
        public IActionResult DepositList()
        {
            var list = _context.transaction
                .Where(t => t.Type == "Credit")
                .OrderByDescending(t => t.Date)
                .ToList();

            return View(list);
        }
        [HttpGet]
        public IActionResult WithdrawAdd()
        {
            return View();
        }
        [HttpPost]
        public IActionResult WithdrawAdd(Transaction transaction)
        {
            if (ModelState.IsValid)
            {
                transaction.Type = "Debit";
                transaction.Date = DateTime.Now;

                var lastbalance = _context.transaction
                    .OrderByDescending(t => t.Id)
                    .Select(t => t.BalanceAfter)
                    .FirstOrDefault();

                if (transaction.Amount > lastbalance)
                {
                    TempData["msg"] = "Insufficient Balance!";
                    return View(transaction);
                }

                transaction.BalanceAfter = lastbalance - transaction.Amount;

                _context.transaction.Add(transaction);
                _context.SaveChanges();
                return RedirectToAction("WithdrawList");
            }

            return View(transaction);
        }
        public IActionResult WithdrawList()
        {
            var list = _context.transaction
                .Where(t => t.Type == "Debit")
                .OrderByDescending(t => t.Date)
                .ToList();

            return View(list);
        }
        public IActionResult Logout()
        {
            HttpContext.Session.Clear();
            return RedirectToAction("Login");
        }
        [HttpGet]
        public IActionResult Payment()
        {
            return View();
        }
    }
}