namespace WebApi.Models
{
    public class Department
    {
        public int Id { get; set; }

        public string Name { get; set; } = string.Empty;

        public string Location { get; set; } = string.Empty;

        // Navigation: one department has many employees.
        public ICollection<Employee> Employees { get; set; } = new List<Employee>();
    }
}
