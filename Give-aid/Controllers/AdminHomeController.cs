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
            ViewBag.PartnersCount = _context.Partners.Count();
            ViewBag.InterestedCount = _context.Volunteers.Count() + _context.Helps.Count();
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
            var latestUsers = _context.Users
                .OrderByDescending(u => u.Id)
                .Take(4)
                .Select(u => new RecentSignupItem
                {
                    Name = u.Name,
                    Category = u.UserRole == "Admin" ? "Admin Account" : "Registered User",
                    Tag = "#" + u.Id
                })
                .ToList();

            var latestVolunteers = _context.Volunteers
                .OrderByDescending(v => v.Id)
                .Take(4)
                .Select(v => new RecentSignupItem
                {
                    Name = v.Name,
                    Category = "Volunteering",
                    Tag = v.Status
                })
                .ToList();

            ViewBag.LatestSignups = latestVolunteers
                .Concat(latestUsers)
                .Take(5)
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
