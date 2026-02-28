using InternshipPortal.Data;
using InternshipPortal.Filters;
using InternshipPortal.Helpers;
using InternshipPortal.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Linq;
using System.Threading.Tasks;

namespace InternshipPortal.Controllers
{
    [StudentAuthorize]
    public class StudentController : Controller
    {
        private readonly ApplicationDbContext _context;

        public StudentController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: Student/Dashboard
        public async Task<IActionResult> Dashboard()
        {
            int studentId = HttpContext.Session.GetInt32("UserId") ?? 0;

            ViewBag.TotalApplications = await _context.Applications
                .CountAsync(a => a.StudentId == studentId);

            ViewBag.PendingApplications = await _context.Applications
                .CountAsync(a => a.StudentId == studentId && a.Status == "Pending");

            ViewBag.ApprovedApplications = await _context.Applications
                .CountAsync(a => a.StudentId == studentId && a.Status == "Approved");

            ViewBag.RejectedApplications = await _context.Applications
                .CountAsync(a => a.StudentId == studentId && a.Status == "Rejected");

            // Get recent applications
            var recentApplications = await _context.Applications
                .Include(a => a.Opportunity)
                    .ThenInclude(o => o.Employer)
                .Where(a => a.StudentId == studentId)
                .OrderByDescending(a => a.DateApplied)
                .Take(5)
                .ToListAsync();

            return View(recentApplications);
        }

        // GET: Student/EditProfile
        public async Task<IActionResult> EditProfile()
        {
            int studentId = HttpContext.Session.GetInt32("UserId") ?? 0;
            var student = await _context.Students.FindAsync(studentId);

            if (student == null)
            {
                return NotFound();
            }

            return View(student);
        }

        // POST: Student/EditProfile
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EditProfile(
            int StudentId,
            string FullName,
            string Phone,
            string Skills,
            string Bio,
            IFormFile ProfilePicture,
            IFormFile CNICFrontImage,
            IFormFile CNICBackImage,
            IFormFile Resume)
        {
            int sessionStudentId = HttpContext.Session.GetInt32("UserId") ?? 0;

            if (sessionStudentId != StudentId)
            {
                return BadRequest();
            }

            var student = await _context.Students.FindAsync(StudentId);

            if (student == null)
            {
                return NotFound();
            }

            // Update text fields
            student.FullName = FullName;
            student.Phone = Phone;
            student.Skills = Skills ?? "";
            student.Bio = Bio ?? "";

            // Handle Profile Picture Upload
            if (ProfilePicture != null && ProfilePicture.Length > 0)
            {
                // Delete old profile picture
                if (!string.IsNullOrEmpty(student.ProfilePicture))
                {
                    FileUploadHelper.DeleteFile(student.ProfilePicture);
                }
                // Upload new profile picture
                student.ProfilePicture = await FileUploadHelper.UploadFileAsync(ProfilePicture, "profiles");
            }

            // Handle CNIC Front Upload
            if (CNICFrontImage != null && CNICFrontImage.Length > 0)
            {
                // Delete old CNIC front
                if (!string.IsNullOrEmpty(student.CNICFrontImage))
                {
                    FileUploadHelper.DeleteFile(student.CNICFrontImage);
                }
                // Upload new CNIC front
                student.CNICFrontImage = await FileUploadHelper.UploadFileAsync(CNICFrontImage, "cnic");
            }

            // Handle CNIC Back Upload
            if (CNICBackImage != null && CNICBackImage.Length > 0)
            {
                // Delete old CNIC back
                if (!string.IsNullOrEmpty(student.CNICBackImage))
                {
                    FileUploadHelper.DeleteFile(student.CNICBackImage);
                }
                // Upload new CNIC back
                student.CNICBackImage = await FileUploadHelper.UploadFileAsync(CNICBackImage, "cnic");
            }

            // Handle Resume Upload
            if (Resume != null && Resume.Length > 0)
            {
                // Delete old resume
                if (!string.IsNullOrEmpty(student.ResumePath))
                {
                    FileUploadHelper.DeleteFile(student.ResumePath);
                }
                // Upload new resume
                student.ResumePath = await FileUploadHelper.UploadFileAsync(Resume, "resumes");
            }

            // Update session
            HttpContext.Session.SetString("UserName", student.FullName);

            // Mark entity as modified
            _context.Entry(student).State = EntityState.Modified;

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

        // GET: Student/ApplicationStatus
        public async Task<IActionResult> ApplicationStatus()
        {
            int studentId = HttpContext.Session.GetInt32("UserId") ?? 0;

            var applications = await _context.Applications
                .Include(a => a.Opportunity)
                    .ThenInclude(o => o.Employer)
                .Where(a => a.StudentId == studentId)
                .OrderByDescending(a => a.DateApplied)
                .ToListAsync();

            return View(applications);
        }

        // POST: Student/WithdrawApplication
        [HttpPost]
        public async Task<IActionResult> WithdrawApplication(int id)
        {
            int studentId = HttpContext.Session.GetInt32("UserId") ?? 0;

            var application = await _context.Applications
                .FirstOrDefaultAsync(a => a.ApplicationId == id && a.StudentId == studentId);

            if (application != null && application.Status == "Pending")
            {
                _context.Applications.Remove(application);
                await _context.SaveChangesAsync();
                TempData["Success"] = "Application withdrawn successfully!";
            }
            else
            {
                TempData["Error"] = "Cannot withdraw this application.";
            }

            return RedirectToAction("ApplicationStatus");
        }
    }
}