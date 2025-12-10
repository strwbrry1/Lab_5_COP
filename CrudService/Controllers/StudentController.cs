using CrudService.Db;
using CrudService.Entities;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CrudService.Controllers
{
    [Route("[controller]")]
    [ApiController]
    public class StudentController(AppDbContext appDbContext) : ControllerBase
    {
        private readonly AppDbContext _appDbContext = appDbContext;

        [HttpGet]
        public IActionResult GetAll()
        {
            var students = _appDbContext.Students
                .Include(s => s.Course)
                .ToList();
            return Ok(students);
        }

        [HttpGet("{id}")]
        public IActionResult GetById(string id)
        {
            var student = _appDbContext.Students
                .Include(s => s.Course)
                .FirstOrDefault(s => s.Id == id);

            if (student == null) return NotFound($"Student with id {id} not found");
            return Ok(student);
        }

        [HttpPost]
        public IActionResult Create([FromBody] StudentDto model)
        {
            try
            {
                var course = _appDbContext.Courses.Find(model.CourseId);
                if (course == null) return BadRequest("Course not found");

                var student = new Student(
                    Guid.NewGuid().ToString(),
                    model.FIO,
                    model.Description,
                    course,
                    model.Grant
                );

                _appDbContext.Students.Add(student);
                _appDbContext.SaveChanges();
                return Ok(student);
            }
            catch (Exception ex)
            {
                return StatusCode(500, "Error creating student");
            }
        }

        [HttpPut("{id}")]
        public IActionResult Update(string id, [FromBody] StudentDto model)
        {
            try
            {
                var student = _appDbContext.Students.Find(id);
                if (student == null) return NotFound("Student not found");

                var course = _appDbContext.Courses.Find(model.CourseId);
                if (course == null) return BadRequest("Course not found");

                student.FIO = model.FIO;
                student.Description = model.Description;
                student.CourseId = model.CourseId;
                student.Course = course;
                student.Grant = model.Grant;

                _appDbContext.SaveChanges();
                return Ok(student);
            }
            catch (Exception ex)
            {
                return StatusCode(500, "Error updating student");
            }
        }

        [HttpDelete("{id}")]
        public IActionResult Delete(string id)
        {
            try
            {
                var student = _appDbContext.Students.Find(id);
                if (student == null) return NotFound();

                _appDbContext.Students.Remove(student);
                _appDbContext.SaveChanges();
                return NoContent();
            }
            catch (Exception ex)
            {
                return StatusCode(500, "Error deleting student");
            }
        }

    }
}
