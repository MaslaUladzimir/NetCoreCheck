using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebApi.Data;
using WebApi.Dtos;
using WebApi.Models;

namespace WebApi.Controllers
{
    public class DepartmentsController : CommonController
    {
        private readonly AppDbContext _db;

        public DepartmentsController(AppDbContext db)
        {
            _db = db;
        }

        [HttpGet]
        public async Task<ActionResult<List<DepartmentDto>>> GetDepartments(CancellationToken cancellationToken)
        {
            var departments = await _db.Departments
                .AsNoTracking()
                .OrderBy(d => d.Name)
                .Select(d => new DepartmentDto(d.Id, d.Name, d.Location, d.Employees.Count))
                .ToListAsync(cancellationToken);

            return Ok(departments);
        }

        [HttpGet("{id:int}")]
        public async Task<ActionResult<DepartmentDto>> GetDepartment(int id, CancellationToken cancellationToken)
        {
            var department = await _db.Departments
                .AsNoTracking()
                .Where(d => d.Id == id)
                .Select(d => new DepartmentDto(d.Id, d.Name, d.Location, d.Employees.Count))
                .FirstOrDefaultAsync(cancellationToken);

            return department is null ? NotFound() : Ok(department);
        }

        [HttpPost]
        public async Task<ActionResult<DepartmentDto>> CreateDepartment(UpsertDepartmentDto request, CancellationToken cancellationToken)
        {
            var department = new Department { Name = request.Name, Location = request.Location };

            _db.Departments.Add(department);
            await _db.SaveChangesAsync(cancellationToken);

            var dto = new DepartmentDto(department.Id, department.Name, department.Location, 0);
            return CreatedAtAction(nameof(GetDepartment), new { id = department.Id }, dto);
        }

        [HttpPut("{id:int}")]
        public async Task<IActionResult> UpdateDepartment(int id, UpsertDepartmentDto request, CancellationToken cancellationToken)
        {
            var department = await _db.Departments.FindAsync(new object?[] { id }, cancellationToken);
            if (department is null)
            {
                return NotFound();
            }

            department.Name = request.Name;
            department.Location = request.Location;

            await _db.SaveChangesAsync(cancellationToken);
            return NoContent();
        }

        [HttpDelete("{id:int}")]
        public async Task<IActionResult> DeleteDepartment(int id, CancellationToken cancellationToken)
        {
            var department = await _db.Departments.FindAsync(new object?[] { id }, cancellationToken);
            if (department is null)
            {
                return NotFound();
            }

            var hasEmployees = await _db.Employees.AnyAsync(e => e.DepartmentId == id, cancellationToken);
            if (hasEmployees)
            {
                return Conflict("Cannot delete a department that still has employees assigned to it.");
            }

            _db.Departments.Remove(department);
            await _db.SaveChangesAsync(cancellationToken);
            return NoContent();
        }
    }
}
