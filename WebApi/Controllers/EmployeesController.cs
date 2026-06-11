using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebApi.Data;
using WebApi.Dtos;
using WebApi.Models;

namespace WebApi.Controllers
{
    public class EmployeesController : CommonController
    {
        private readonly AppDbContext _db;

        public EmployeesController(AppDbContext db)
        {
            _db = db;
        }

        // GET api/employees?pageNumber=1&pageSize=10&departmentId=1&search=ali
        [HttpGet]
        public async Task<ActionResult<PagedResult<EmployeeDto>>> GetEmployees(
            [FromQuery] int pageNumber = 1,
            [FromQuery] int pageSize = 10,
            [FromQuery] int? departmentId = null,
            [FromQuery] string? search = null,
            CancellationToken cancellationToken = default)
        {
            pageNumber = Math.Max(pageNumber, 1);
            pageSize = Math.Clamp(pageSize, 1, 100);

            var query = _db.Employees.AsNoTracking().AsQueryable();

            if (departmentId is not null)
            {
                query = query.Where(e => e.DepartmentId == departmentId);
            }

            if (!string.IsNullOrWhiteSpace(search))
            {
                query = query.Where(e =>
                    e.FirstName.Contains(search) ||
                    e.LastName.Contains(search) ||
                    e.Email.Contains(search));
            }

            var totalCount = await query.CountAsync(cancellationToken);

            var items = await query
                .OrderBy(e => e.LastName)
                .ThenBy(e => e.FirstName)
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .Select(e => new EmployeeDto(e.Id, e.FirstName, e.LastName, e.Email, e.HireDate, e.DepartmentId, e.Department!.Name))
                .ToListAsync(cancellationToken);

            return Ok(new PagedResult<EmployeeDto>
            {
                Items = items,
                PageNumber = pageNumber,
                PageSize = pageSize,
                TotalCount = totalCount
            });
        }

        [HttpGet("{id:int}")]
        public async Task<ActionResult<EmployeeDto>> GetEmployee(int id, CancellationToken cancellationToken)
        {
            var employee = await _db.Employees
                .AsNoTracking()
                .Where(e => e.Id == id)
                .Select(e => new EmployeeDto(e.Id, e.FirstName, e.LastName, e.Email, e.HireDate, e.DepartmentId, e.Department!.Name))
                .FirstOrDefaultAsync(cancellationToken);

            return employee is null ? NotFound() : Ok(employee);
        }

        [HttpPost]
        public async Task<ActionResult<EmployeeDto>> CreateEmployee(UpsertEmployeeDto request, CancellationToken cancellationToken)
        {
            var department = await _db.Departments.FindAsync(new object?[] { request.DepartmentId }, cancellationToken);
            if (department is null)
            {
                return BadRequest($"Department {request.DepartmentId} does not exist.");
            }

            var employee = new Employee
            {
                FirstName = request.FirstName,
                LastName = request.LastName,
                Email = request.Email,
                HireDate = request.HireDate,
                DepartmentId = request.DepartmentId
            };

            _db.Employees.Add(employee);
            await _db.SaveChangesAsync(cancellationToken);

            var dto = new EmployeeDto(employee.Id, employee.FirstName, employee.LastName, employee.Email, employee.HireDate, employee.DepartmentId, department.Name);
            return CreatedAtAction(nameof(GetEmployee), new { id = employee.Id }, dto);
        }

        [HttpPut("{id:int}")]
        public async Task<IActionResult> UpdateEmployee(int id, UpsertEmployeeDto request, CancellationToken cancellationToken)
        {
            var employee = await _db.Employees.FindAsync(new object?[] { id }, cancellationToken);
            if (employee is null)
            {
                return NotFound();
            }

            var departmentExists = await _db.Departments.AnyAsync(d => d.Id == request.DepartmentId, cancellationToken);
            if (!departmentExists)
            {
                return BadRequest($"Department {request.DepartmentId} does not exist.");
            }

            employee.FirstName = request.FirstName;
            employee.LastName = request.LastName;
            employee.Email = request.Email;
            employee.HireDate = request.HireDate;
            employee.DepartmentId = request.DepartmentId;

            await _db.SaveChangesAsync(cancellationToken);
            return NoContent();
        }

        [HttpDelete("{id:int}")]
        public async Task<IActionResult> DeleteEmployee(int id, CancellationToken cancellationToken)
        {
            var employee = await _db.Employees.FindAsync(new object?[] { id }, cancellationToken);
            if (employee is null)
            {
                return NotFound();
            }

            _db.Employees.Remove(employee);
            await _db.SaveChangesAsync(cancellationToken);
            return NoContent();
        }
    }
}
