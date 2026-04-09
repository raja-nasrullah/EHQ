using Microsoft.AspNetCore.Mvc;
using EHQ.Models;
using EHQ.Data;
using Microsoft.AspNetCore.Identity;
using System.Threading.Tasks;
using MongoDB.Driver;
using System.Collections.Generic;

namespace EHQ.Controllers
{
    public class StudentsController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly PasswordHasher<Student> _hasher = new PasswordHasher<Student>();

        public StudentsController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: Students
        public async Task<IActionResult> Index()
        {
            // MongoDB equivalent of ToListAsync()
            var students = await _context.Students.Find(_ => true).ToListAsync();
            return View(students);
        }

        // GET: Students/Create
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Student student)
        {
            if (ModelState.IsValid)
            {
                if (!string.IsNullOrEmpty(student.Password))
                {
                    student.Password = _hasher.HashPassword(student, student.Password);
                }

                // MongoDB: Just insert, no SaveChanges needed
                await _context.Students.InsertOneAsync(student);
                return RedirectToAction(nameof(Index));
            }
            return View(student);
        }

        // GET: Students/Edit/5
        public async Task<IActionResult> Edit(string id) // Changed to string
        {
            if (string.IsNullOrEmpty(id)) return NotFound();

            var student = await _context.Students.Find(s => s.Id == id).FirstOrDefaultAsync();
            if (student == null) return NotFound();

            return View(student);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(string id, Student student) // Changed to string
        {
            if (id != student.Id) return NotFound();

            if (ModelState.IsValid)
            {
                // Fetch existing record to check password
                var existingStudent = await _context.Students.Find(s => s.Id == id).FirstOrDefaultAsync();
                if (existingStudent == null) return NotFound();

                if (!string.IsNullOrWhiteSpace(student.Password) && student.Password != existingStudent.Password)
                {
                    student.Password = _hasher.HashPassword(student, student.Password);
                }
                else
                {
                    student.Password = existingStudent.Password;
                }

                // MongoDB: Use ReplaceOneAsync to update the whole document
                await _context.Students.ReplaceOneAsync(s => s.Id == id, student);
                return RedirectToAction(nameof(Index));
            }
            return View(student);
        }

        // GET: Students/Delete/5
        public async Task<IActionResult> Delete(string id) // Changed to string
        {
            if (string.IsNullOrEmpty(id)) return NotFound();

            var student = await _context.Students.Find(s => s.Id == id).FirstOrDefaultAsync();
            if (student == null) return NotFound();

            return View(student);
        }

        // POST: Students/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(string id) // Changed to string
        {
            // MongoDB: Use DeleteOneAsync
            var result = await _context.Students.DeleteOneAsync(s => s.Id == id);

            if (result.IsAcknowledged)
            {
                return RedirectToAction(nameof(Index));
            }
            return NotFound();
        }
    }
}