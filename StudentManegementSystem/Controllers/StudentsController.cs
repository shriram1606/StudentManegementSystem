using Microsoft.AspNetCore.Mvc;
using StudentManagementSystem.Models;
using StudentManagementSystem.Repositories;

namespace StudentManagementSystem.Controllers
{
    [Microsoft.AspNetCore.Authorization.Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class StudentsController : ControllerBase
    {
        private readonly IStudentRepository _repository;

        // Injecting the Repository
        public StudentsController(IStudentRepository repository)
        {
            _repository = repository;
        }

        // 1. Get list of all students (GET All)
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Student>>> GetStudents()
        {
            //to check the middlewear exception are work or not
           // throw new Exception("this error is an global exception middlewear!");
            var students = await _repository.GetAllAsync();
            return Ok(students);
        }

        // 2. Get student details by ID (GET by ID)
        [HttpGet("{id}")]
        public async Task<ActionResult<Student>> GetStudent(int id)
        {
            var student = await _repository.GetByIdAsync(id);
            if (student == null)
            {
                return NotFound("Student not found.");
            }
            return Ok(student);
        }

        // 3. Add a new student (POST - Add)
        [HttpPost]
        public async Task<ActionResult<Student>> CreateStudent(Student student)
        {
            await _repository.AddAsync(student);
            return CreatedAtAction(nameof(GetStudent), new { id = student.Id }, student);
        }

        // 4. Update student information (PUT - Update)
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateStudent(int id, Student student)
        {
            if (id != student.Id)
            {
                return BadRequest("ID mismatch.");
            }

            await _repository.UpdateAsync(student);
            return NoContent();
        }

        // 5. Remove student information (DELETE)
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteStudent(int id)
        {
            var student = await _repository.GetByIdAsync(id);
            if (student == null)
            {
                return NotFound();
            }

            await _repository.DeleteAsync(id);
            return NoContent();
        }
    }
}