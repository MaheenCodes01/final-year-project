using InternshipPortal.Data;
using InternshipPortal.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Diagnostics;
using System.Linq;

namespace InternshipPortal.Controllers
{
    public class HomeController : Controller
    {
        private readonly ApplicationDbContext _context;

        public HomeController(ApplicationDbContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            // Get latest 6 opportunities from database (NOT hardcoded)
            var latestOpportunities = _context.Opportunities
                .Include(o => o.Employer)
                .Where(o => o.IsActive)
                .OrderByDescending(o => o.PostedDate)
                .Take(6)
                .ToList();

            // Pass stats to view
            ViewBag.TotalOpportunities = _context.Opportunities.Count(o => o.IsActive);
            ViewBag.TotalCompanies = _context.Employers.Count(e => e.IsApproved);
            ViewBag.TotalStudents = _context.Students.Count(s => s.IsApproved);
            ViewBag.TotalApplications = _context.Applications.Count();

            return View(latestOpportunities);
        }

        public IActionResult About()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}