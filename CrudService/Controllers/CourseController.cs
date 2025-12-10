using CrudService.Db;
using CrudService.Entities;
using Microsoft.AspNetCore.Mvc;

namespace CrudService.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class CourseController(AppDbContext appDbContext) : ControllerBase
    {
        private AppDbContext _appDbContext = appDbContext;

        [HttpGet]
        public IActionResult GetAll()
        {
            return Ok(_appDbContext.Courses.ToList());
        }

        [HttpGet("{id}")]
        public IActionResult GetById(string id)
        {
            var form = _appDbContext.Courses
                .FirstOrDefault(s => s.Id == id);

            if (form == null) return NotFound($"Course with id {id} not found");
            return Ok(form);
        }

        [HttpPost]
        public IActionResult Create([FromBody] CourseDto form)
        {
            try
            {
                Course course = new Course(Guid.NewGuid().ToString(), form.Name);
                _appDbContext.Courses.Add(course);
                _appDbContext.SaveChanges();
                return Ok(course);
            }
            catch (Exception ex)
            {
                return StatusCode(500, "Error creating course");
            }
        }

        [HttpPut("{id}")]
        public IActionResult Update(string id, [FromBody] CourseDto updatedModel)
        {
            try
            {
                Course? model = _appDbContext.Courses.Find(id);
                if (model == null) return NotFound("Course not found");

                model.Name = updatedModel.Name;
                _appDbContext.SaveChanges();
                return Ok(model);
            }
            catch (Exception ex)
            {
                return StatusCode(500, "Error updating course");
            }
        }

        [HttpDelete("{id}")]
        public IActionResult Delete(string id)
        {
            try
            {
                var course = _appDbContext.Courses.Find(id);
                if (course == null) return NotFound();
                _appDbContext.Courses.Remove(course);
                return NoContent();
            }
            catch (Exception ex)
            {
                return StatusCode(500, "Error deleting course");
            }
        }
    }
}
