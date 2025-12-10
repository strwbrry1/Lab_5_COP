namespace CrudService.Entities
{
    public class StudentDto
    {
        public required string FIO { get; set; }
        public required string Description { get; set; }
        public required string CourseId { get; set; }
        public double? Grant { get; set; }


    }
}
