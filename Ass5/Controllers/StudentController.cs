    using Microsoft.AspNetCore.Mvc;
using Ass5.Models;
using System.Collections.Generic;

namespace Ass5.Controllers
{
    public class StudentController : Controller
    {
        public IActionResult Index()
        {
            // Sample data
            var students = new List<Student>
            {
                new Student { Name = "Alice", Course = "Math" },
                new Student { Name = "Bob", Course = "Science" },
                new Student { Name = "Charlie", Course = "History" }
            };

            return View(students); // Passing the list to the view
        }
    }
}
