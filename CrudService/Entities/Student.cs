namespace CrudService.Entities
{
    public class Student
    {
        public string Id { get; set; }
        public string FIO { get; set; }

        public string Description { get; set; }
        public string CourseId { get; set; }
        public Course Course { get; set; }
        public double? Grant { get; set; }

        public Student() { }

        public Student(string id, string fIO, string description, Course course, double? grant = null)
        {
            Id = id;
            FIO = fIO;
            Description = description;
            Course = course;
            CourseId = course.Id;
            Grant = grant;
        }
    }
}
