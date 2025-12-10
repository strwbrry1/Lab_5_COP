using CrudService.Db;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CrudService.Controllers
{
    [ApiController]
    [Route("reports")]
    public class ReportDataController : ControllerBase
    {
        private readonly AppDbContext _db;

        public ReportDataController(AppDbContext db)
        {
            _db = db;
        }

        /// <summary>
        /// Возвращает список студентов со стипендией и краткой характеристикой
        /// Формат: List<string>
        /// </summary>
        [HttpGet("students/grants-info")]
        public async Task<IActionResult> GetStudentsWithGrantsInfo()
        {
            var students = await _db.Students
                .Where(s => s.Grant != null && s.Grant > 0)
                .Select(s =>
                    $"{s.FIO}: {s.Description}"
                )
                .ToListAsync();

            return Ok(students);
        }
    }
}
