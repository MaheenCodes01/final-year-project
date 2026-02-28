using InternshipPortal.Data;
using InternshipPortal.Filters;
using InternshipPortal.Helpers;
using InternshipPortal.Models;
using InternshipPortal.Models.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Linq;
using System.Threading.Tasks;

namespace InternshipPortal.Controllers
{
    [EmployerAuthorize]
    public class EmployerController : Controller
    {
        private readonly ApplicationDbContext _context;

        public EmployerController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: Employer/Dashboard
        public async Task<IActionResult> Dashboard()
        {
            int employerId = HttpContext.Session.GetInt32("UserId") ?? 0;

            ViewBag.TotalPosts = await _context.Opportunities
                .CountAsync(o => o.EmployerId == employerId && o.IsActive);

            ViewBag.TotalApplications = await _context.Applications
                .Include(a => a.Opportunity)
                .CountAsync(a => a.Opportunity.EmployerId == employerId);

            ViewBag.PendingApplications = await _context.Applications
                .Include(a => a.Opportunity)
                .CountAsync(a => a.Opportunity.EmployerId == employerId && a.Status == "Pending");

            ViewBag.ApprovedApplications = await _context.Applications
                .Include(a => a.Opportunity)
                .CountAsync(a => a.Opportunity.EmployerId == employerId && a.Status == "Approved");

            // Get recent opportunities
            var recentOpportunities = await _context.Opportunities
                .Include(o => o.Applications)
                .Where(o => o.EmployerId == employerId && o.IsActive)
                .OrderByDescending(o => o.PostedDate)
                .Take(5)
                .ToListAsync();

            return View(recentOpportunities);
        }

        // GET: Employer/PostOpportunity
        public IActionResult PostOpportunity()
        {
            return View();
        }

        // POST: Employer/PostOpportunity
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> PostOpportunity(OpportunityViewModel model)
        {
            if (ModelState.IsValid)
            {
                int employerId = HttpContext.Session.GetInt32("UserId") ?? 0;

                var opportunity = new Opportunity
                {
                    EmployerId = employerId,
                    Title = model.Title,
                    Description = model.Description,
                    Type = model.Type,
                    Nature = model.Nature,
                    Mode = model.Mode,
                    Stipend = model.Stipend,
                    Duration = model.Duration,
                    IsActive = true
                };

                _context.Opportunities.Add(opportunity);
                await _context.SaveChangesAsync();

                TempData["Success"] = "Opportunity posted successfully!";
                return RedirectToAction("ManagePosts");
            }

            return View(model);
        }

        // GET: Employer/ManagePosts
        public async Task<IActionResult> ManagePosts()
        {
            int employerId = HttpContext.Session.GetInt32("UserId") ?? 0;

            var opportunities = await _context.Opportunities
                .Include(o => o.Applications)
                .Where(o => o.EmployerId == employerId)
                .OrderByDescending(o => o.PostedDate)
                .ToListAsync();

            return View(opportunities);
        }

        // GET: Employer/EditPost
        public async Task<IActionResult> EditPost(int id)
        {
            int employerId = HttpContext.Session.GetInt32("UserId") ?? 0;

            var opportunity = await _context.Opportunities
                .FirstOrDefaultAsync(o => o.OpportunityId == id && o.EmployerId == employerId);

            if (opportunity == null)
            {
                return NotFound();
            }

            var model = new OpportunityViewModel
            {
                OpportunityId = opportunity.OpportunityId,
                Title = opportunity.Title,
                Description = opportunity.Description,
                Type = opportunity.Type,
                Nature = opportunity.Nature,
                Mode = opportunity.Mode,
                Stipend = opportunity.Stipend,
                Duration = opportunity.Duration
            };

            return View(model);
        }

        // POST: Employer/EditPost
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EditPost(OpportunityViewModel model)
        {
            if (ModelState.IsValid)
            {
                int employerId = HttpContext.Session.GetInt32("UserId") ?? 0;

                var opportunity = await _context.Opportunities
                    .FirstOrDefaultAsync(o => o.OpportunityId == model.OpportunityId && o.EmployerId == employerId);

                if (opportunity == null)
                {
                    return NotFound();
                }

                opportunity.Title = model.Title;
                opportunity.Description = model.Description;
                opportunity.Type = model.Type;
                opportunity.Nature = model.Nature;
                opportunity.Mode = model.Mode;
                opportunity.Stipend = model.Stipend;
                opportunity.Duration = model.Duration;

                await _context.SaveChangesAsync();
                TempData["Success"] = "Opportunity updated successfully!";

                return RedirectToAction("ManagePosts");
            }

            return View(model);
        }

        // POST: Employer/DeletePost
        [HttpPost]
        public async Task<IActionResult> DeletePost(int id)
        {
            int employerId = HttpContext.Session.GetInt32("UserId") ?? 0;

            var opportunity = await _context.Opportunities
                .FirstOrDefaultAsync(o => o.OpportunityId == id && o.EmployerId == employerId);

            if (opportunity != null)
            {
                opportunity.IsActive = false;
                await _context.SaveChangesAsync();
                TempData["Success"] = "Opportunity deleted successfully!";
            }

            return RedirectToAction("ManagePosts");
        }

        // GET: Employer/ViewApplications
        public async Task<IActionResult> ViewApplications(int id)
        {
            int employerId = HttpContext.Session.GetInt32("UserId") ?? 0;

            var opportunity = await _context.Opportunities
                .Include(o => o.Applications)
                    .ThenInclude(a => a.Student)
                .FirstOrDefaultAsync(o => o.OpportunityId == id && o.EmployerId == employerId);

            if (opportunity == null)
            {
                return NotFound();
            }

            return View(opportunity);
        }

        // POST: Employer/UpdateApplicationStatus
        [HttpPost]
        public async Task<IActionResult> UpdateApplicationStatus(int applicationId, string status, int opportunityId)
        {
            var application = await _context.Applications
                .Include(a => a.Opportunity)
                .FirstOrDefaultAsync(a => a.ApplicationId == applicationId);

            if (application != null && application.Opportunity.EmployerId == HttpContext.Session.GetInt32("UserId"))
            {
                application.Status = status;
                await _context.SaveChangesAsync();
                TempData["Success"] = $"Application status updated to {status}!";
            }

            return RedirectToAction("ViewApplications", new { id = opportunityId });
        }

        // GET: Employer/EditProfile
        public async Task<IActionResult> EditProfile()
        {
            int employerId = HttpContext.Session.GetInt32("UserId") ?? 0;
            var employer = await _context.Employers.FindAsync(employerId);

            if (employer == null)
            {
                return NotFound();
            }

            return View(employer);
        }

        // POST: Employer/EditProfile
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EditProfile(
            int EmployerId,
            string CompanyName,
            string Phone,
            string About,
            string Address,
            IFormFile CompanyLogo)
        {
            int sessionEmployerId = HttpContext.Session.GetInt32("UserId") ?? 0;

            if (sessionEmployerId != EmployerId)
            {
                return BadRequest();
            }

            var employer = await _context.Employers.FindAsync(EmployerId);

            if (employer == null)
            {
                return NotFound();
            }

            // Update text fields
            employer.CompanyName = CompanyName;
            employer.Phone = Phone;
            employer.About = About ?? "";
            employer.Address = Address ?? "";

            // Handle Company Logo Upload
            if (CompanyLogo != null && CompanyLogo.Length > 0)
            {
                // Delete old logo
                if (!string.IsNullOrEmpty(employer.CompanyLogo))
                {
                    FileUploadHelper.DeleteFile(employer.CompanyLogo);
                }
                // Upload new logo
                employer.CompanyLogo = await FileUploadHelper.UploadFileAsync(CompanyLogo, "logos");
            }

            // Update session
            HttpContext.Session.SetString("UserName", employer.CompanyName);

            // Mark entity as modified
            _context.Entry(employer).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
                TempData["Success"] = "Profile updated successfully!";
            }
            catch (Exception ex)
            {
                TempData["Error"] = "Error updating profile: " + ex.Message;
            }

            return RedirectToAction("EditProfile");
        }
    }
}