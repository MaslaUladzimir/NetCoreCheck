using System.ComponentModel.DataAnnotations;

namespace WebApi.Models
{
    public class Employee
    {
        [Key]
        public int Id { get; set; }

        public string FirstName { get; set; } = string.Empty;

        public string LastName { get; set; } = string.Empty;

        public string Email { get; set; } = string.Empty;

        public DateTime HireDate { get; set; }

        // Foreign key: one employee belongs to a single department.
        public int DepartmentId { get; set; }

        public Department? Department { get; set; }
    }
}
