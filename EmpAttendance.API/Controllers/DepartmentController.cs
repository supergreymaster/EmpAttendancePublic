using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using EmpAttendance.Infrastructure;
using EmpAttendance.Domain.DTO.Department;
using EmpAttendance.Domain.Entities;

[ApiController]
[Route("api/[controller]")]
public class DepartmentController : ControllerBase
{
    private readonly AppDbContext _db;
    public DepartmentController(AppDbContext db) => _db = db;

    /* Список */
    [HttpGet]
    public async Task<IEnumerable<DepartmentResponseDto>> GetAll()
        => await _db.Departments
        .Where(d => d.Deleted == null)
            .Select(d => new DepartmentResponseDto(d.Id, d.Title))
            .ToListAsync();


    [HttpGet("tree")]
    public async Task<IEnumerable<DepartmentTreeDto>> GetFullTree()
    {
        // Грузим все департаменты
        var departments = await _db.Departments
            .Where(d => d.Deleted == null)
            .Select(d => new { d.Id, d.Title })
            .ToListAsync();

        // Грузим все связи
        var links = await _db.DepartmentLinks
            .Select(l => new { l.DepartmentId, l.SuperiorDepartmentId })
            .ToListAsync();

        // Строим словарь департаментов
        var departmentDict = departments.ToDictionary(
            d => d.Id,
            d => new DepartmentTreeDto(d.Id, d.Title, new List<DepartmentTreeDto>())
        );

        // Определяем корни
        var rootDepartments = new List<DepartmentTreeDto>();

        foreach (var dept in departmentDict.Values)
        {
            // Пытаемся найти родителя
            var parentLink = links.FirstOrDefault(l => l.DepartmentId == dept.Id);

            if (parentLink == null || parentLink.SuperiorDepartmentId == null)
            {
                // Это корень
                rootDepartments.Add(dept);
            }
            else
            {
                // Есть родитель → добавляем в Children родителя
                if (departmentDict.TryGetValue(parentLink.SuperiorDepartmentId, out var parentDept))
                {
                    parentDept.Children.Add(dept);
                }
            }
        }

        return rootDepartments;
    }


    /* ===== Создать департамент ===== */
    // POST api/departments
    [HttpPost]
    public async Task<ActionResult<int>> Create([FromBody] DepartmentCreateDto dto)
    {
        var department = new Department
        {
            Title = dto.Title,
            CreateBy = "API",
            CreateAt = DateTime.Now
        };

        _db.Departments.Add(department);
        await _db.SaveChangesAsync();

        return Ok(department.Id);
    }

    /* ===== Удалить департамент (soft delete, если не является родителем) ===== */
    // POST api/departments/delete
    [HttpPost("delete")]
    public async Task<IActionResult> SoftDelete([FromBody] int id)
    {
        /// Проверяем — есть ли дочерние департаменты
        bool hasChildren = await _db.DepartmentLinks
            .AnyAsync(l => l.SuperiorDepartmentId == id);

        if (hasChildren)
        {
            return BadRequest("Нельзя удалить департамент, у которого есть подчинённые департаменты.");
        }

        // Проверяем — есть ли пользователи в департаменте
        bool hasWorkers = await _db.Workers
            .AnyAsync(w => w.Department.Id == id && w.Department.Deleted == null);

        if (hasWorkers)
        {
            return BadRequest("Нельзя удалить департамент, в котором есть сотрудники.");
        }

        // Сам департамент
        var d = await _db.Departments.FirstOrDefaultAsync(x => x.Id == id && x.Deleted == null);

        if (d == null) return NotFound();

        d.Deleted = DateTime.Now;
        d.UpdateAt = DateTime.Now;
        d.UpdateBy = "API";

        await _db.SaveChangesAsync();
        return NoContent();
    }

    /* ===== Изменить департамент ===== */
    // PUT api/departments
    [HttpPut("edit")]
    public async Task<IActionResult> Update([FromBody] DepartmentUpdateDto dto)
    {
        var d = await _db.Departments.FirstOrDefaultAsync(x => x.Id == dto.Id && x.Deleted == null);

        if (d == null) return NotFound();

        d.Title = dto.Title;
        d.UpdateAt = DateTime.Now;
        d.UpdateBy = "API";

        await _db.SaveChangesAsync();
        return NoContent();
    }

    [HttpPost("departmentLinks")]
    public async Task<IActionResult> CreateLink([FromBody] DepartmentLinkCreateDto dto)
    {
        var link = new DepartmentLink
        {
            DepartmentId = dto.DepartmentId,
            SuperiorDepartmentId = dto.SuperiorDepartmentId ?? 1
        };

        _db.DepartmentLinks.Add(link);
        await _db.SaveChangesAsync();

        return Ok(link.Id);
    }
}
