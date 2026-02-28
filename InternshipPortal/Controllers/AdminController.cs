using InternshipPortal.Data;
using InternshipPortal.Filters;
using InternshipPortal.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Linq;
using System.Threading.Tasks;

namespace InternshipPortal.Controllers
{
    [AdminAuthorize]
    public class AdminController : Controller
    {
        private readonly ApplicationDbContext _context;

        public AdminController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: Admin/Dashboard
        public async Task<IActionResult> Dashboard()
        {
            ViewBag.PendingStudents = await _context.Students.CountAsync(s => !s.IsApproved);
            ViewBag.PendingEmployers = await _context.Employers.CountAsync(e => !e.IsApproved);
            ViewBag.TotalStudents = await _context.Students.CountAsync(s => s.IsApproved);
            ViewBag.TotalEmployers = await _context.Employers.CountAsync(e => e.IsApproved);
            ViewBag.TotalOpportunities = await _context.Opportunities.CountAsync(o => o.IsActive);
            ViewBag.TotalApplications = await _context.Applications.CountAsync();

            return View();
        }

        // GET: Admin/PendingStudents
        public async Task<IActionResult> PendingStudents()
        {
            var pendingStudents = await _context.Students
                .Where(s => !s.IsApproved)
                .OrderByDescending(s => s.CreatedDate)
                .ToListAsync();

            return View(pendingStudents);
        }

        // GET: Admin/PendingEmployers
        public async Task<IActionResult> PendingEmployers()
        {
            var pendingEmployers = await _context.Employers
                .Where(e => !e.IsApproved)
                .OrderByDescending(e => e.CreatedDate)
                .ToListAsync();

            return View(pendingEmployers);
        }

        // POST: Admin/ApproveStudent
        [HttpPost]
        public async Task<IActionResult> ApproveStudent(int id)
        {
            var student = await _context.Students.FindAsync(id);
            if (student != null)
            {
                student.IsApproved = true;
                await _context.SaveChangesAsync();
                TempData["Success"] = $"{student.FullName} has been approved!";
            }

            return RedirectToAction("PendingStudents");
        }

        // POST: Admin/RejectStudent
        [HttpPost]
        public async Task<IActionResult> RejectStudent(int id)
        {
            var student = await _context.Students.FindAsync(id);
            if (student != null)
            {
                _context.Students.Remove(student);
                await _context.SaveChangesAsync();
                TempData["Success"] = "Student profile has been rejected and removed.";
            }

            return RedirectToAction("PendingStudents");
        }

        // POST: Admin/ApproveEmployer
        [HttpPost]
        public async Task<IActionResult> ApproveEmployer(int id)
        {
            var employer = await _context.Employers.FindAsync(id);
            if (employer != null)
            {
                employer.IsApproved = true;
                await _context.SaveChangesAsync();
                TempData["Success"] = $"{employer.CompanyName} has been approved!";
            }

            return RedirectToAction("PendingEmployers");
        }

        // POST: Admin/RejectEmployer
        [HttpPost]
        public async Task<IActionResult> RejectEmployer(int id)
        {
            var employer = await _context.Employers.FindAsync(id);
            if (employer != null)
            {
                _context.Employers.Remove(employer);
                await _context.SaveChangesAsync();
                TempData["Success"] = "Employer profile has been rejected and removed.";
            }

            return RedirectToAction("PendingEmployers");
        }

        // GET: Admin/AllStudents
        public async Task<IActionResult> AllStudents()
        {
            var students = await _context.Students
                .Where(s => s.IsApproved)
                .OrderByDescending(s => s.CreatedDate)
                .ToListAsync();

            return View(students);
        }

        // GET: Admin/AllEmployers
        public async Task<IActionResult> AllEmployers()
        {
            var employers = await _context.Employers
                .Where(e => e.IsApproved)
                .OrderByDescending(e => e.CreatedDate)
                .ToListAsync();

            return View(employers);
        }

        // GET: Admin/ManageOpportunities
        public async Task<IActionResult> ManageOpportunities()
        {
            var opportunities = await _context.Opportunities
                .Include(o => o.Employer)
                .Include(o => o.Applications)
                .OrderByDescending(o => o.PostedDate)
                .ToListAsync();

            return View(opportunities);
        }

        // POST: Admin/DeleteOpportunity
        [HttpPost]
        public async Task<IActionResult> DeleteOpportunity(int id)
        {
            var opportunity = await _context.Opportunities.FindAsync(id);
            if (opportunity != null)
            {
                opportunity.IsActive = false;
                await _context.SaveChangesAsync();
                TempData["Success"] = "Opportunity has been deactivated.";
            }

            return RedirectToAction("ManageOpportunities");
        }

        // GET: Admin/ViewStudentDetails
        public async Task<IActionResult> ViewStudentDetails(int id)
        {
            var student = await _context.Students
                .Include(s => s.Applications)
                    .ThenInclude(a => a.Opportunity)
                .FirstOrDefaultAsync(s => s.StudentId == id);

            if (student == null)
            {
                return NotFound();
            }

            return View(student);
        }

        // GET: Admin/ViewEmployerDetails
        public async Task<IActionResult> ViewEmployerDetails(int id)
        {
            var employer = await _context.Employers
                .Include(e => e.Opportunities)
                    .ThenInclude(o => o.Applications)
                .FirstOrDefaultAsync(e => e.EmployerId == id);

            if (employer == null)
            {
                return NotFound();
            }

            return View(employer);
        }
    }
}