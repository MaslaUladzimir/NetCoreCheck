using System.ComponentModel.DataAnnotations;

namespace WebApi.Dtos
{
    public record DepartmentDto(int Id, string Name, string Location, int EmployeeCount);

    public record UpsertDepartmentDto(
        [Required, MaxLength(100)] string Name,
        [Required, MaxLength(100)] string Location);
}
