using Microsoft.AspNetCore.Mvc;
using Ass6.Models;
using System.Collections.Generic;
using System.Linq;

namespace Ass6.Controllers
{
    public class StudentController : Controller
    {
        // In-memory list to act as database
        private static List<Student> students = new List<Student>();
        private static int nextId = 1;

        // READ: List all students
        public IActionResult Index()
        {
            return View(students);
        }

        // CREATE: Show form
        public IActionResult Create()
        {
            return View();
        }

        // CREATE: Handle POST form
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(Student student)
        {
            if (ModelState.IsValid)
            {
                student.Id = nextId++;
                students.Add(student);
                return RedirectToAction(nameof(Index));
            }
            return View(student);
        }

        // UPDATE: Show edit form
        public IActionResult Edit(int id)
        {
            var student = students.FirstOrDefault(s => s.Id == id);
            if (student == null) return NotFound();
            return View(student);
        }

        // UPDATE: Handle edit POST
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(Student student)
        {
            if (ModelState.IsValid)
            {
                var existing = students.FirstOrDefault(s => s.Id == student.Id);
                if (existing == null) return NotFound();
                existing.Name = student.Name;
                existing.Course = student.Course;
                return RedirectToAction(nameof(Index));
            }
            return View(student);
        }

        // DELETE: Show confirmation
        public IActionResult Delete(int id)
        {
            var student = students.FirstOrDefault(s => s.Id == id);
            if (student == null) return NotFound();
            return View(student);
        }

        // DELETE: Handle POST
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteConfirmed(int id)
        {
            var student = students.FirstOrDefault(s => s.Id == id);
            if (student != null) students.Remove(student);
            return RedirectToAction(nameof(Index));
        }
    }
}
