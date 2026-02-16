using Ass8.Data;
using Ass8.Models;
using Microsoft.EntityFrameworkCore;

namespace Ass8.Repositories
{
    public class StudentRepository : IStudentRepository
    {
        private readonly AppDbContext _context;

        public StudentRepository(AppDbContext context)
        {
            _context = context;
        }

        public IEnumerable<Student> GetAll()
        {
            return _context.Students.ToList();
        }

        public Student GetById(int id)
        {
            return _context.Students.FirstOrDefault(s => s.Id == id);
        }

        public void Add(Student student)
        {
            _context.Students.Add(student);
            Save();
        }

        public void Update(Student student)
        {
            _context.Students.Update(student);
            Save();
        }

        public void Delete(int id)
        {
            var student = GetById(id);
            if(student != null)
            {
                _context.Students.Remove(student);
                Save();
            }
        }

        public void Save()
        {
            _context.SaveChanges();
        }
    }
}
