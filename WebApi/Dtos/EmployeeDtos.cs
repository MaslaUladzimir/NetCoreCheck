using System.ComponentModel.DataAnnotations;

namespace WebApi.Dtos
{
    public record EmployeeDto(int Id, string FirstName, string LastName, string Email, DateTime HireDate, int DepartmentId, string DepartmentName);

    public record UpsertEmployeeDto(
        [Required, MaxLength(50)] string FirstName,
        [Required, MaxLength(50)] string LastName,
        [Required, EmailAddress] string Email,
        DateTime HireDate,
        int DepartmentId);
}
