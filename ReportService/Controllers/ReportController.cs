using Microsoft.AspNetCore.Mvc;

namespace ReportService.Controllers
{
    [ApiController]
    [Route("reports")]
    public class ReportController : Controller
    {
        private readonly StudentsApiClient _client;

        public ReportController(StudentsApiClient client)
        {
            _client = client;
        }

        [HttpGet("students/grants-info")]
        public async Task<IActionResult> GetStudentsGrantInfoReport()
        {
            try
            {
                var data = await _client.GetStudentsGrantInfoAsync();

                return Ok(new
                {
                    success = true,
                    count = data.Count,
                    items = data,
                    timestamp = DateTime.UtcNow
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    success = false,
                    message = ex.Message
                });
            }
        }
    }
}
