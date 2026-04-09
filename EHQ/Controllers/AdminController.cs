using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Http;
using EHQ.Models;
using EHQ.Data;
using MongoDB.Driver;
using System.Threading.Tasks;

namespace EHQ.Controllers
{
    public class AdminController : Controller
    {
        private readonly ApplicationDbContext _context;

        public AdminController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index() // Added async Task
        {
            // 1. SECURITY CHECK: If not an Admin, redirect to Login
            if (HttpContext.Session.GetString("Role") != "Admin")
            {
                return RedirectToAction("Login", "Portal");
            }

            // 2. Calculate statistics for the dashboard
            // MongoDB uses CountDocumentsAsync for counting
            ViewBag.StudentCount = await _context.Students.CountDocumentsAsync(_ => true);
            ViewBag.TeacherCount = await _context.Teachers.CountDocumentsAsync(_ => true);

            // Summing up the 'Remaining balance' column
            // We use the LINQ extension provided by the MongoDB Driver
            var students = await _context.Students.Find(_ => true).ToListAsync();
            ViewBag.TotalPending = students.Sum(s => s.RemainingBalance);

            // 3. Return the dashboard view
            return View("~/Views/Admin/dashboard.cshtml");
        }
    }
}