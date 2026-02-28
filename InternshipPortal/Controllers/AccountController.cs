using InternshipPortal.Data;
using InternshipPortal.Models;
using InternshipPortal.Models.ViewModels;
using InternshipPortal.Helpers;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Linq;
using System.Threading.Tasks;

namespace InternshipPortal.Controllers
{
    public class AccountController : Controller
    {
        private readonly ApplicationDbContext _context;

        public AccountController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: Account/Register
        public IActionResult Register()
        {
            return View();
        }

        // POST: Account/RegisterStudent
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> RegisterStudent(RegisterStudentViewModel model)
        {
            if (ModelState.IsValid)
            {
                // Check if email already exists
                var existingStudent = await _context.Students.FirstOrDefaultAsync(s => s.Email == model.Email);
                var existingEmployer = await _context.Employers.FirstOrDefaultAsync(e => e.Email == model.Email);
                var existingAdmin = await _context.Admins.FirstOrDefaultAsync(a => a.Email == model.Email);

                if (existingStudent != null || existingEmployer != null || existingAdmin != null)
                {
                    TempData["Error"] = "This email is already registered!";
                    return RedirectToAction("Register");
                }

                // Upload files
                string profilePicPath = await FileUploadHelper.UploadFileAsync(model.ProfilePicture, "profiles");
                string cnicFrontPath = await FileUploadHelper.UploadFileAsync(model.CNICFrontImage, "cnic");
                string cnicBackPath = await FileUploadHelper.UploadFileAsync(model.CNICBackImage, "cnic");

                // NEW: Upload Resume
                string resumePath = await FileUploadHelper.UploadFileAsync(model.Resume, "resumes");

                // Create student
                var student = new Student
                {
                    FullName = model.FullName,
                    Email = model.Email,
                    PasswordHash = BCrypt.Net.BCrypt.HashPassword(model.Password),
                    Phone = model.Phone,
                    Skills = model.Skills,
                    Bio = model.Bio,
                    ProfilePicture = profilePicPath,
                    CNICFrontImage = cnicFrontPath,
                    CNICBackImage = cnicBackPath,
                    ResumePath = resumePath, // NEW: Save resume path
                    IsApproved = false
                };

                _context.Students.Add(student);
                await _context.SaveChangesAsync();

                TempData["Success"] = "Registration successful! Your account has been created and is pending admin approval. You will be able to login once the admin approves your account.";
                return RedirectToAction("Login");
            }

            TempData["Error"] = "Please correct the errors and try again.";
            return RedirectToAction("Register");
        }

        // POST: Account/RegisterEmployer
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> RegisterEmployer(RegisterEmployerViewModel model)
        {
            if (ModelState.IsValid)
            {
                // Check if email already exists
                var existingStudent = await _context.Students.FirstOrDefaultAsync(s => s.Email == model.Email);
                var existingEmployer = await _context.Employers.FirstOrDefaultAsync(e => e.Email == model.Email);
                var existingAdmin = await _context.Admins.FirstOrDefaultAsync(a => a.Email == model.Email);

                if (existingStudent != null || existingEmployer != null || existingAdmin != null)
                {
                    TempData["Error"] = "This email is already registered!";
                    return RedirectToAction("Register");
                }

                // Upload files
                string logoPath = await FileUploadHelper.UploadFileAsync(model.CompanyLogo, "logos");
                string documentPath = await FileUploadHelper.UploadFileAsync(model.CompanyRegistrationDocument, "documents");

                // Create employer
                var employer = new Employer
                {
                    CompanyName = model.CompanyName,
                    Email = model.Email,
                    PasswordHash = BCrypt.Net.BCrypt.HashPassword(model.Password),
                    Phone = model.Phone,
                    About = model.About,
                    Address = model.Address,
                    CompanyLogo = logoPath,
                    CompanyRegistrationDocument = documentPath,
                    IsApproved = false
                };

                _context.Employers.Add(employer);
                await _context.SaveChangesAsync();

                TempData["Success"] = "Registration successful! Your account has been created and is pending admin approval. You will be able to login once the admin approves your account.";
                return RedirectToAction("Login");
            }

            TempData["Error"] = "Please correct the errors and try again.";
            return RedirectToAction("Register");
        }

        // GET: Account/Login
        public IActionResult Login()
        {
            return View();
        }

        // POST: Account/Login
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(LoginViewModel model)
        {
            if (ModelState.IsValid)
            {
                // Check Admin
                var admin = await _context.Admins.FirstOrDefaultAsync(a => a.Email == model.Email);
                if (admin != null && BCrypt.Net.BCrypt.Verify(model.Password, admin.PasswordHash))
                {
                    HttpContext.Session.SetInt32("UserId", admin.AdminId);
                    HttpContext.Session.SetString("UserRole", "Admin");
                    HttpContext.Session.SetString("UserName", "Admin");
                    return RedirectToAction("Dashboard", "Admin");
                }

                // Check Student
                var student = await _context.Students.FirstOrDefaultAsync(s => s.Email == model.Email);
                if (student != null && BCrypt.Net.BCrypt.Verify(model.Password, student.PasswordHash))
                {
                    if (!student.IsApproved)
                    {
                        TempData["Error"] = "Your account is pending admin approval. Please wait for the admin to approve your account before you can login.";
                        return View(model);
                    }

                    HttpContext.Session.SetInt32("UserId", student.StudentId);
                    HttpContext.Session.SetString("UserRole", "Student");
                    HttpContext.Session.SetString("UserName", student.FullName);
                    return RedirectToAction("Dashboard", "Student");
                }

                // Check Employer
                var employer = await _context.Employers.FirstOrDefaultAsync(e => e.Email == model.Email);
                if (employer != null && BCrypt.Net.BCrypt.Verify(model.Password, employer.PasswordHash))
                {
                    if (!employer.IsApproved)
                    {
                        TempData["Error"] = "Your account is pending admin approval. Please wait for the admin to approve your account before you can login.";
                        return View(model);
                    }

                    HttpContext.Session.SetInt32("UserId", employer.EmployerId);
                    HttpContext.Session.SetString("UserRole", "Employer");
                    HttpContext.Session.SetString("UserName", employer.CompanyName);
                    return RedirectToAction("Dashboard", "Employer");
                }

                TempData["Error"] = "Invalid email or password!";
            }

            return View(model);
        }

        // GET: Account/Logout
        public IActionResult Logout()
        {
            HttpContext.Session.Clear();
            return RedirectToAction("Index", "Home");
        }
    }
}