namespace CrudService.Entities
{
    public class Course
    {
        public string Id { get; set; }
        public string Name { get; set; }

        public Course(string id, string name)
        {
            Id = id;
            Name = name;
        }

        public Course()
        {

        }
    }
}
