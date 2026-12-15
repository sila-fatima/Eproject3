using Give_aid.Models;
using Microsoft.AspNetCore.Mvc;
using System.Globalization;

namespace Give_aid.Controllers
{
    public class AdminHomeController : Controller
    {
        private readonly ApplicationDbContext _context;

        public AdminHomeController(ApplicationDbContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            // 1. Top 4 Stat Cards
            ViewBag.TotalRaised = _context.Donations.Sum(d => (long?)d.Amount) ?? 0;
            ViewBag.PartnersCount = _context.Partners.Count(p => p.Status == "Accepted");
            ViewBag.InterestedCount = _context.Volunteers.Count(v => v.Status == "Pending");
            ViewBag.UpcomingEventsCount = _context.Events.Count(e => e.Date >= DateTime.Today);

            // 2. Last 6 Months Donations Bar Chart
            var currentMonthStart = new DateTime(DateTime.Now.Year, DateTime.Now.Month, 1);
            var sixMonthsAgo = currentMonthStart.AddMonths(-5);

            var recentDonations = _context.Donations
                .Where(d => d.CreatedAt >= sixMonthsAgo)
                .Select(d => new { d.CreatedAt, d.Amount })
                .ToList();

            var monthlyStats = new List<MonthlyDonationStat>();
            for (int i = 5; i >= 0; i--)
            {
                var targetMonth = currentMonthStart.AddMonths(-i);
                var sum = recentDonations
                    .Where(d => d.CreatedAt.Year == targetMonth.Year && d.CreatedAt.Month == targetMonth.Month)
                    .Sum(d => d.Amount);

                monthlyStats.Add(new MonthlyDonationStat
                {
                    MonthLabel = targetMonth.ToString("MMM", CultureInfo.InvariantCulture),
                    TotalAmount = sum
                });
            }

            long maxAmount = monthlyStats.Max(m => m.TotalAmount);
            foreach (var item in monthlyStats)
            {
                item.HeightPercent = maxAmount > 0
                    ? Math.Max(8, (int)Math.Round((double)item.TotalAmount / maxAmount * 100))
                    : 8;
                item.IsHighest = maxAmount > 0 && item.TotalAmount == maxAmount;
            }
            ViewBag.MonthlyStats = monthlyStats;

            // 3. Latest Sign-ups (Latest Volunteers + Users + Partners)

            ViewBag.LatestSignups = _context.Users
     .Where(u => u.UserRole == "User")
     .OrderByDescending(u => u.Id)
     .Take(5)
     .Select(u => new RecentSignupItem
     {
         Name = u.Name,
         Category = "Registered User",
         Tag = "#" + u.Id
     })
     .ToList();

            return View();
        }
    }
    

    public class MonthlyDonationStat
    {
        public string MonthLabel { get; set; } = "";
        public long TotalAmount { get; set; }
        public int HeightPercent { get; set; }
        public bool IsHighest { get; set; }
    }

    public class RecentSignupItem
    {
        public string Name { get; set; } = "";
        public string Category { get; set; } = "";
        public string Tag { get; set; } = "";
    }
}
