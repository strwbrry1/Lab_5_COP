namespace ReportService
{
    public class StudentsApiClient
    {
        private readonly HttpClient _http;

        public StudentsApiClient(HttpClient http)
        {
            _http = http;
        }

        /// <summary>
        /// Получает строки отчёта от CrudService
        /// </summary>
        public async Task<List<string>> GetStudentsGrantInfoAsync()
        {
            var result =
                await _http.GetFromJsonAsync<List<string>>("reports/students/grants-info");

            return result ?? new List<string>();
        }
    }
}
