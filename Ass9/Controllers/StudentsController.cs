using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Asp.Versioning;
using AutoMapper;
using Ass9.Data;
using Ass9.DTOs;
using Ass9.Models;

namespace Ass9.Controllers
{
    [ApiController]
    [Route("api/v{version:apiVersion}/[controller]")]
    [ApiVersion("1.0")]
    public class StudentsController : ControllerBase
    {
        private readonly AppDbContext _context;
        private readonly IMapper _mapper;

        public StudentsController(AppDbContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        // GET api/v1.0/students
        [HttpGet]
        public async Task<ActionResult<IEnumerable<StudentDto>>> GetStudents()
        {
            var students = await _context.Students.AsNoTracking().ToListAsync();
            return Ok(_mapper.Map<List<StudentDto>>(students));
        }

        // GET api/v1.0/students/5
        [HttpGet("{id}")]
        public async Task<ActionResult<StudentDto>> GetStudent(int id)
        {
            var student = await _context.Students.AsNoTracking().FirstOrDefaultAsync(s => s.Id == id);
            if (student == null)
                return NotFound();

            return Ok(_mapper.Map<StudentDto>(student));
        }

        // POST api/v1.0/students
        [HttpPost]
        public IActionResult Create([FromBody] StudentDto dto)
        {
            var student = _mapper.Map<Student>(dto);
            _context.Students.Add(student);
            await _context.SaveChangesAsync();

            var resultDto = _mapper.Map<StudentDto>(student);
            return CreatedAtAction(nameof(GetStudent), new { id = student.Id, version = "1.0" }, resultDto);
        }

        // PUT api/v1.0/students/5
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateStudent(int id, [FromBody] StudentDto dto)
        {
            if (id != dto.Id)
                return BadRequest("ID mismatch");

            var student = await _context.Students.FindAsync(id);
            if (student == null)
                return NotFound();

            _mapper.Map(dto, student);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        // DELETE api/v1.0/students/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteStudent(int id)
        {
            var student = await _context.Students.FindAsync(id);
            if (student == null)
                return NotFound();

            _context.Students.Remove(student);
            await _context.SaveChangesAsync();

            return NoContent();
        }
    }
}
