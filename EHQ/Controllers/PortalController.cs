using Microsoft.AspNetCore.Mvc;
using EHQ.Models;
using EHQ.Data; // Ensure this points to your new ApplicationDbContext
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using System.Threading.Tasks;
using MongoDB.Driver; // Required for MongoDB
using System;

namespace EHQ.Controllers
{
    public class PortalController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly PasswordHasher<object> _passwordHasher = new PasswordHasher<object>();

        public PortalController(ApplicationDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public IActionResult Login() => View();

        [HttpPost]
        public async Task<IActionResult> Login(string UserType, string Email, string Password)
        {
            if (string.IsNullOrEmpty(Email) || string.IsNullOrEmpty(Password))
            {
                ViewBag.Error = "Please enter both Email and Password.";
                return View();
            }

            string cleanEmail = Email.Trim().ToLower();

            // --- ADMIN LOGIC ---
            if (UserType == "Admin")
            {
                if (cleanEmail == "admin@ehq.com" && Password == "admin123")
                {
                    HttpContext.Session.SetString("Role", "Admin");
                    return RedirectToAction("Index", "Admin");
                }
            }

            // --- STUDENT LOGIC ---
            else if (UserType == "Student")
            {
                // MongoDB: Find by Email
                var student = await _context.Students.Find(s => s.Email.ToLower() == cleanEmail).FirstOrDefaultAsync();

                if (student != null)
                {
                    var result = _passwordHasher.VerifyHashedPassword(student, student.Password, Password);
                    if (result == PasswordVerificationResult.Success)
                    {
                        HttpContext.Session.SetString("Role", "Student");
                        HttpContext.Session.SetString("UserId", student.Id); // Store as String
                        return RedirectToAction("StudentProfile", new { id = student.Id });
                    }
                }
            }

            // --- TEACHER LOGIC ---
            else if (UserType == "Teacher")
            {
                // MongoDB: Find by Email
                var teacher = await _context.Teachers.Find(t => t.Email.ToLower() == cleanEmail).FirstOrDefaultAsync();

                if (teacher != null)
                {
                    var result = _passwordHasher.VerifyHashedPassword(teacher, teacher.Password, Password);
                    if (result == PasswordVerificationResult.Success)
                    {
                        HttpContext.Session.SetString("Role", "Teacher");
                        HttpContext.Session.SetString("UserId", teacher.Id); // Store as String
                        return RedirectToAction("TeacherProfile", new { id = teacher.Id });
                    }
                }
            }

            ViewBag.Error = "Invalid Login Attempt. Check your credentials.";
            return View();
        }

        public async Task<IActionResult> StudentProfile(string id) // id is now string
        {
            // Security Check: Compare session string ID with parameter ID
            if (HttpContext.Session.GetString("Role") != "Student" || HttpContext.Session.GetString("UserId") != id)
            {
                return RedirectToAction("Login");
            }

            var student = await _context.Students.Find(s => s.Id == id).FirstOrDefaultAsync();
            if (student == null) return NotFound();
            return View(student);
        }

        public async Task<IActionResult> TeacherProfile(string id) // id is now string
        {
            // Security Check
            if (HttpContext.Session.GetString("Role") != "Teacher" || HttpContext.Session.GetString("UserId") != id)
            {
                return RedirectToAction("Login");
            }

            var teacher = await _context.Teachers.Find(t => t.Id == id).FirstOrDefaultAsync();
            if (teacher == null) return NotFound();
            return View(teacher);
        }

        public IActionResult Logout()
        {
            HttpContext.Session.Clear();
            return RedirectToAction("Login");
        }
    }
}