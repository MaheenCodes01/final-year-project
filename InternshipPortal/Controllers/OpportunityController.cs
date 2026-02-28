using InternshipPortal.Data;
using InternshipPortal.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Linq;
using System.Threading.Tasks;

namespace InternshipPortal.Controllers
{
    public class OpportunityController : Controller
    {
        private readonly ApplicationDbContext _context;

        public OpportunityController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: Opportunity/Internships
        public async Task<IActionResult> Internships(string search, string nature, string mode)
        {
            var query = _context.Opportunities
                .Include(o => o.Employer)
                .Where(o => o.IsActive && o.Type == "Internship");

            if (!string.IsNullOrEmpty(search))
            {
                query = query.Where(o => o.Title.Contains(search) || o.Description.Contains(search));
            }

            if (!string.IsNullOrEmpty(nature))
            {
                query = query.Where(o => o.Nature == nature);
            }

            if (!string.IsNullOrEmpty(mode))
            {
                query = query.Where(o => o.Mode == mode);
            }

            var opportunities = await query
                .OrderByDescending(o => o.PostedDate)
                .ToListAsync();

            ViewBag.Search = search;
            ViewBag.Nature = nature;
            ViewBag.Mode = mode;

            return View(opportunities);
        }

        // GET: Opportunity/FreelancingTasks
        public async Task<IActionResult> FreelancingTasks(string search, string nature, string mode)
        {
            var query = _context.Opportunities
                .Include(o => o.Employer)
                .Where(o => o.IsActive && o.Type == "Freelancing");

            if (!string.IsNullOrEmpty(search))
            {
                query = query.Where(o => o.Title.Contains(search) || o.Description.Contains(search));
            }

            if (!string.IsNullOrEmpty(nature))
            {
                query = query.Where(o => o.Nature == nature);
            }

            if (!string.IsNullOrEmpty(mode))
            {
                query = query.Where(o => o.Mode == mode);
            }

            var opportunities = await query
                .OrderByDescending(o => o.PostedDate)
                .ToListAsync();

            ViewBag.Search = search;
            ViewBag.Nature = nature;
            ViewBag.Mode = mode;

            return View(opportunities);
        }

        // GET: Opportunity/Details

        //public async Task<IActionResult> Details(int id)
        //{
        //    var opportunity = await _context.Opportunities
        //        .Include(o => o.Employer)
        //        .Include(o => o.Applications)
        //        .FirstOrDefaultAsync(o => o.OpportunityId == id && o.IsActive);

        //    if (opportunity == null)
        //    {
        //        return NotFound();
        //    }

        //    // Check if student already applied
        //    var userRole = HttpContext.Session.GetString("UserRole");
        //    if (userRole == "Student")
        //    {
        //        int studentId = HttpContext.Session.GetInt32("UserId") ?? 0;
        //        var hasApplied = await _context.Applications
        //            .AnyAsync(a => a.OpportunityId == id && a.StudentId == studentId);
        //        ViewBag.HasApplied = hasApplied;
        //    }

        //    return View(opportunity);
        //}

        // GET: Opportunity/Details
        public async Task<IActionResult> Details(int id)
        {
            var opportunity = await _context.Opportunities
                .Include(o => o.Employer)
                .Include(o => o.Applications)
                .FirstOrDefaultAsync(o => o.OpportunityId == id);

            if (opportunity == null)
            {
                TempData["Error"] = "Opportunity not found.";
                return RedirectToAction("Internships");
            }

            // ✅ NEW: Check if opportunity is inactive
            if (!opportunity.IsActive)
            {
                TempData["Error"] = "This opportunity is no longer available.";
                return RedirectToAction("Internships");
            }

            // Check if student already applied
            var userRole = HttpContext.Session.GetString("UserRole");
            if (userRole == "Student")
            {
                int studentId = HttpContext.Session.GetInt32("UserId") ?? 0;
                var hasApplied = await _context.Applications
                    .AnyAsync(a => a.OpportunityId == id && a.StudentId == studentId);
                ViewBag.HasApplied = hasApplied;
            }

            return View(opportunity);
        }

        // POST: Opportunity/Apply
        //    [HttpPost]
        //    public async Task<IActionResult> Apply(int id)
        //    {
        //        var userRole = HttpContext.Session.GetString("UserRole");

        //        if (userRole != "Student")
        //        {
        //            TempData["Error"] = "Only students can apply for opportunities!";
        //            return RedirectToAction("Details", new { id });
        //        }

        //        int studentId = HttpContext.Session.GetInt32("UserId") ?? 0;

        //        // Check if already applied
        //        var existingApplication = await _context.Applications
        //            .FirstOrDefaultAsync(a => a.OpportunityId == id && a.StudentId == studentId);

        //        if (existingApplication != null)
        //        {
        //            TempData["Error"] = "You have already applied for this opportunity!";
        //            return RedirectToAction("Details", new { id });
        //        }

        //        var application = new Application
        //        {
        //            OpportunityId = id,
        //            StudentId = studentId,
        //            Status = "Pending"
        //        };

        //        _context.Applications.Add(application);
        //        await _context.SaveChangesAsync();

        //        TempData["Success"] = "Application submitted successfully!";
        //        return RedirectToAction("Details", new { id });
        //    }
        // POST: Opportunity/Apply
        [HttpPost]
        public async Task<IActionResult> Apply(int id)
        {
            var userRole = HttpContext.Session.GetString("UserRole");

            if (userRole != "Student")
            {
                TempData["Error"] = "Only students can apply for opportunities!";
                return RedirectToAction("Details", new { id });
            }

            int studentId = HttpContext.Session.GetInt32("UserId") ?? 0;

            // ✅ NEW: Check if opportunity is still active
            var opportunity = await _context.Opportunities.FindAsync(id);
            if (opportunity == null || !opportunity.IsActive)
            {
                TempData["Error"] = "This opportunity is no longer available.";
                return RedirectToAction("Internships");
            }

            // Check if already applied
            var existingApplication = await _context.Applications
                .FirstOrDefaultAsync(a => a.OpportunityId == id && a.StudentId == studentId);

            if (existingApplication != null)
            {
                TempData["Error"] = "You have already applied for this opportunity!";
                return RedirectToAction("Details", new { id });
            }

            var application = new Application
            {
                OpportunityId = id,
                StudentId = studentId,
                Status = "Pending"
            };

            _context.Applications.Add(application);
            await _context.SaveChangesAsync();

            TempData["Success"] = "Application submitted successfully!";
            return RedirectToAction("Details", new { id });
        }
    }
}