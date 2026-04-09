using Microsoft.AspNetCore.Mvc;
using EHQ.Models;
using EHQ.Data;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Hosting;
using MongoDB.Driver;
using System.IO;
using System.Threading.Tasks;

namespace EHQ.Controllers
{
    public class TeachersController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly PasswordHasher<Teacher> _hasher = new PasswordHasher<Teacher>();
        private readonly IWebHostEnvironment _webHostEnvironment;

        public TeachersController(ApplicationDbContext context, IWebHostEnvironment webHostEnvironment)
        {
            _context = context;
            _webHostEnvironment = webHostEnvironment;
        }

        // GET: Teachers
        public async Task<IActionResult> Index()
        {
            var teachers = await _context.Teachers.Find(_ => true).ToListAsync();
            return View(teachers);
        }

        public IActionResult Create() => View();

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Teacher teacher, IFormFile? CvFile)
        {
            if (ModelState.IsValid)
            {
                if (CvFile != null && CvFile.Length > 0)
                {
                    teacher.Cv = await SaveFile(CvFile);
                }

                if (!string.IsNullOrEmpty(teacher.Password))
                {
                    teacher.Password = _hasher.HashPassword(teacher, teacher.Password);
                }

                // MongoDB: Direct insertion
                await _context.Teachers.InsertOneAsync(teacher);
                return RedirectToAction(nameof(Index));
            }
            return View(teacher);
        }

        // GET: Teachers/Edit/5
        public async Task<IActionResult> Edit(string id) // Changed to string
        {
            if (string.IsNullOrEmpty(id)) return NotFound();

            var teacher = await _context.Teachers.Find(t => t.Id == id).FirstOrDefaultAsync();
            if (teacher == null) return NotFound();

            return View(teacher);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(string id, Teacher teacher, IFormFile? CvFile) // Changed to string
        {
            if (id != teacher.Id) return NotFound();

            if (ModelState.IsValid)
            {
                var existingTeacher = await _context.Teachers.Find(t => t.Id == id).FirstOrDefaultAsync();
                if (existingTeacher == null) return NotFound();

                // CV logic
                if (CvFile != null && CvFile.Length > 0)
                {
                    teacher.Cv = await SaveFile(CvFile);
                }
                else
                {
                    teacher.Cv = existingTeacher.Cv;
                }

                // Password logic
                if (!string.IsNullOrWhiteSpace(teacher.Password) && teacher.Password != existingTeacher.Password)
                {
                    teacher.Password = _hasher.HashPassword(teacher, teacher.Password);
                }
                else
                {
                    teacher.Password = existingTeacher.Password;
                }

                // MongoDB: Replace the document
                await _context.Teachers.ReplaceOneAsync(t => t.Id == id, teacher);
                return RedirectToAction(nameof(Index));
            }
            return View(teacher);
        }

        // Helper Method (No changes needed, still saves to wwwroot)
        private async Task<string> SaveFile(IFormFile file)
        {
            string uploadsFolder = Path.Combine(_webHostEnvironment.WebRootPath, "uploads/cvs");
            if (!Directory.Exists(uploadsFolder)) Directory.CreateDirectory(uploadsFolder);

            string uniqueFileName = Guid.NewGuid().ToString() + "_" + file.FileName;
            string filePath = Path.Combine(uploadsFolder, uniqueFileName);

            using (var fileStream = new FileStream(filePath, FileMode.Create))
            {
                await file.CopyToAsync(fileStream);
            }

            return "/uploads/cvs/" + uniqueFileName;
        }

        // Combined GET/POST Delete for MongoDB
        public async Task<IActionResult> Delete(string id) // Changed to string
        {
            if (string.IsNullOrEmpty(id)) return NotFound();

            var teacher = await _context.Teachers.Find(t => t.Id == id).FirstOrDefaultAsync();
            if (teacher == null) return NotFound();

            // Optional: Physical file deletion logic could go here

            await _context.Teachers.DeleteOneAsync(t => t.Id == id);
            return RedirectToAction(nameof(Index));
        }
    }
}