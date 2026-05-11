using EmployeeDirectory.API.Data;
using EmployeeDirectory.API.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace EmployeeDirectory.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class EmployeesController : ControllerBase
{
    private readonly AppDbContext _db;

    public EmployeesController(AppDbContext db)
    {
        _db = db;
    }

    // ─────────────────────────────────────────────────────────────
    // GET /api/employees
    // Supports: search, sortBy, sortDesc, page, pageSize
    // ─────────────────────────────────────────────────────────────
    [HttpGet]
    public async Task<IActionResult> GetAll(
        [FromQuery] string? search,
        [FromQuery] string sortBy = "name",
        [FromQuery] bool sortDesc = false,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 5)
    {
        var query = _db.Employees.AsQueryable();

        // Search — contains on Name, Email, Department, Role
        if (!string.IsNullOrWhiteSpace(search))
        {
            var s = search.Trim().ToLower();
            query = query.Where(e =>
                e.Name.ToLower().Contains(s) ||
                e.Email.ToLower().Contains(s) ||
                e.Department.ToLower().Contains(s) ||
                e.Role.ToLower().Contains(s));
        }

        // Sort
        query = sortBy.ToLower() switch
        {
            "email"      => sortDesc ? query.OrderByDescending(e => e.Email)      : query.OrderBy(e => e.Email),
            "department" => sortDesc ? query.OrderByDescending(e => e.Department) : query.OrderBy(e => e.Department),
            "role"       => sortDesc ? query.OrderByDescending(e => e.Role)       : query.OrderBy(e => e.Role),
            "hiredate"   => sortDesc ? query.OrderByDescending(e => e.HireDate)   : query.OrderBy(e => e.HireDate),
            "createdon"  => sortDesc ? query.OrderByDescending(e => e.CreatedOn)  : query.OrderBy(e => e.CreatedOn),
            "modifiedon" => sortDesc ? query.OrderByDescending(e => e.ModifiedOn) : query.OrderBy(e => e.ModifiedOn),
            _            => sortDesc ? query.OrderByDescending(e => e.Name)       : query.OrderBy(e => e.Name),
        };

        var totalCount = await query.CountAsync();
        var totalPages = (int)Math.Ceiling(totalCount / (double)pageSize);

        var employees = await query
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();

        return Ok(new
        {
            data = employees,
            totalCount,
            totalPages,
            currentPage = page,
            pageSize
        });
    }

    // ─────────────────────────────────────────────────────────────
    // GET /api/employees/{id}
    // ─────────────────────────────────────────────────────────────
    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id)
    {
        var employee = await _db.Employees.FindAsync(id);
        if (employee == null) return NotFound(new { message = "Employee not found." });
        return Ok(employee);
    }

    // ─────────────────────────────────────────────────────────────
    // POST /api/employees/json — accepts JSON body
    // ─────────────────────────────────────────────────────────────
    [HttpPost("json")]
    public async Task<IActionResult> CreateFromJson([FromBody] EmployeeRequest request)
    {
        if (!ModelState.IsValid) return BadRequest(ModelState);
        var employee = MapToEmployee(request);
        _db.Employees.Add(employee);
        await _db.SaveChangesAsync();
        return CreatedAtAction(nameof(GetById), new { id = employee.Id }, employee);
    }

    // ─────────────────────────────────────────────────────────────
    // POST /api/employees/form — accepts multipart/form-data
    // ─────────────────────────────────────────────────────────────
    [HttpPost("form")]
    public async Task<IActionResult> CreateFromForm([FromForm] EmployeeRequest request)
    {
        if (!ModelState.IsValid) return BadRequest(ModelState);
        var employee = MapToEmployee(request);
        _db.Employees.Add(employee);
        await _db.SaveChangesAsync();
        return CreatedAtAction(nameof(GetById), new { id = employee.Id }, employee);
    }

    // ─────────────────────────────────────────────────────────────
    // POST /api/employees/query — accepts query string params
    // e.g. POST /api/employees/query?name=John&email=...
    // ─────────────────────────────────────────────────────────────
    [HttpPost("query")]
    public async Task<IActionResult> CreateFromQuery([FromQuery] EmployeeRequest request)
    {
        if (!ModelState.IsValid) return BadRequest(ModelState);
        var employee = MapToEmployee(request);
        _db.Employees.Add(employee);
        await _db.SaveChangesAsync();
        return CreatedAtAction(nameof(GetById), new { id = employee.Id }, employee);
    }

    // ─────────────────────────────────────────────────────────────
    // DELETE /api/employees/{id}
    // ─────────────────────────────────────────────────────────────
    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var employee = await _db.Employees.FindAsync(id);
        if (employee == null) return NotFound(new { message = "Employee not found." });
        _db.Employees.Remove(employee);
        await _db.SaveChangesAsync();
        return NoContent();
    }

    // ─────────────────────────────────────────────────────────────
    // Helper
    // ─────────────────────────────────────────────────────────────
    private static Employee MapToEmployee(EmployeeRequest r) => new()
    {
        Name       = r.Name,
        Email      = r.Email,
        Department = r.Department,
        Role       = r.Role,
        HireDate   = r.HireDate,
        CreatedOn  = DateTime.UtcNow,
        ModifiedOn = DateTime.UtcNow
    };
}

// ─────────────────────────────────────────────────────────────
// Request DTO — used for all 3 input formats
// ─────────────────────────────────────────────────────────────
public class EmployeeRequest
{
    [System.ComponentModel.DataAnnotations.Required]
    public string Name { get; set; } = string.Empty;

    [System.ComponentModel.DataAnnotations.Required]
    [System.ComponentModel.DataAnnotations.EmailAddress]
    public string Email { get; set; } = string.Empty;

    [System.ComponentModel.DataAnnotations.Required]
    public string Department { get; set; } = string.Empty;

    [System.ComponentModel.DataAnnotations.Required]
    public string Role { get; set; } = string.Empty;

    [System.ComponentModel.DataAnnotations.Required]
    public DateTime HireDate { get; set; }
}
