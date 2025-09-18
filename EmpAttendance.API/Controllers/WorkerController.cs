using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using EmpAttendance.Infrastructure;
using EmpAttendance.Domain.DTO.Worker;
using EmpAttendance.Domain.Entities;

//[Route("api/[controller]")]
//[ApiController]
//public class WorkersController : ControllerBase
//{
//    private readonly AppDbContext _db;
    
//}


[ApiController]
[Route("api/[controller]")]
public class WorkerController : ControllerBase
{
    private readonly AppDbContext _db;
    public WorkerController(AppDbContext db) => _db = db;

    /* Список */
    [HttpGet("by-department")]
    public async Task<List<WorkerResponseDto>> GetByDepartment(int departmentId)
        => await _db.Workers
            .Include(w => w.Position)
            .Include(w => w.Department)
            .Where(w => w.Department.Id == departmentId && w.Deleted == null)
            .Select(w => new WorkerResponseDto(
                w.Id, w.Name,
                w.Position.Title,
                w.Department.Title,
                w.EmploymentDate))
            .ToListAsync();

    ///* Добавить */
    //[HttpPost]
    ////public async Task<ActionResult<WorkerResponseDto>> Create(WorkerCreateDto dto)
    ////{
    ////    var w = new Worker
    ////    {
    ////        Name = dto.Name,
    ////        Address = dto.Address,
    ////        PositionId = dto.PositionId,
    ////        DepartmentId = dto.DepartmentId,
    ////        EmploymentDate = dto.EmploymentDate,
    ////        CreateBy = "API",
    ////        CreateAt = DateTime.Now
    ////    };
    ////    _db.Workers.Add(w);
    ////    await _db.SaveChangesAsync();

    ////    return CreatedAtAction(nameof(GetById), new { id = w.Id },
    ////        new WorkerResponseDto(w.Id, w.Name, "", "", w.EmploymentDate));
    ////}

    /* Получить одного (служебно) */
    [HttpGet("{id}")]
    public async Task<ActionResult<WorkerResponseDto>> GetById(int id)
    {
        var w = await _db.Workers.Include(p => p.Position)
                                 .Include(d => d.Department)
                                 .FirstOrDefaultAsync(x => x.Id == id && x.Deleted == null);
        return w == null ? NotFound() :
            new WorkerResponseDto(w.Id, w.Name, w.Position.Title, w.Department.Title, w.EmploymentDate);
    }

    [HttpGet("byid/{id}")]
    public async Task<ActionResult<WorkerResponseDtoID>> GetWorkerById(int id)
    {
        var w = await _db.Workers
            .Include(p => p.Position)
            .Include(d => d.Department)
            .FirstOrDefaultAsync(x => x.Id == id);

        return w == null ? NotFound() :
            new WorkerResponseDtoID(
                w.Id,
                w.Name,
                w.Address,
                w.PositionId,
                w.Position.Title,
                w.DepartmentId,
                w.Department.Title,
                w.EmploymentDate
            );
    }

    /* === 3) Добавить сотрудника === */
    // POST api/workers
    [HttpPost]
    public async Task<ActionResult<int>> Create(WorkerCreateDto dto)
    {
        var w = new Worker
        {
            Name = dto.Name,
            Address = dto.Address,
            PositionId = dto.PositionId,
            DepartmentId = dto.DepartmentId,
            EmploymentDate = dto.EmploymentDate,
            CreateBy = "API",
            CreateAt = DateTime.Now
        };
        _db.Workers.Add(w);
        await _db.SaveChangesAsync();
        return Ok(w.Id);
    }

    /* === 4) Обновить сотрудника === */
    // PUT api/workers
    [HttpPut]
    public async Task<IActionResult> Update(WorkerUpdateDto dto)
    {
        var w = await _db.Workers.FirstOrDefaultAsync(x => x.Id == dto.Id && x.Deleted == null);
        if (w is null) return NotFound();

        w.Name = dto.Name;
        w.Address = dto.Address;
        w.PositionId = dto.PositionId;
        w.EmploymentDate = dto.EmploymentDate;
        w.UpdateAt = DateTime.Now;
        w.UpdateBy = "API";
        await _db.SaveChangesAsync();
        return NoContent();
    }

    //[HttpDelete("{id:int}")]
    //public async Task<IActionResult> Delete(int id, CancellationToken ct)
    //{
    //    var entity = await _db.Workers.FirstOrDefaultAsync(w => w.Id == id, ct);
    //    if (entity is null) return NotFound();

    //    if (entity.Deleted is null)                         
    //    {
    //        entity.Deleted = DateTime.UtcNow;
    //        entity.UpdateBy = User.Identity?.Name;
    //        entity.UpdateAt = DateTime.UtcNow;
    //        await _db.SaveChangesAsync(ct);
    //    }

    //    return NoContent();                            
    //}


    // ───────────── 1.  Soft-delete ─────────────
    // DELETE api/workers/{id}
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id, CancellationToken ct)
    {
        var w = await _db.Workers.FirstOrDefaultAsync(x => x.Id == id, ct);
        if (w is null) return NotFound();

        if (w.Deleted is null)
        {
            w.Deleted = DateTime.UtcNow;
            w.UpdateBy = User.Identity?.Name;
            w.UpdateAt = DateTime.UtcNow;
        }

        await _db.SaveChangesAsync(ct);
        return NoContent();
    }

    // ───────────── 2.  Смена департамента ─────────────
    // PUT api/workers/{id}/department/{newDepartmentId}
    [HttpPut("{id:int}/department/{newDepartmentId:int}")]
    public async Task<IActionResult> ChangeDepartment(
        int id, int newDepartmentId, CancellationToken ct)
    {
        var w = await _db.Workers.FirstOrDefaultAsync(x => x.Id == id, ct);
        if (w is null || w.Deleted != null) return NotFound();

        var exist = await _db.Departments.AnyAsync(p => p.Id == newDepartmentId, ct);
        if (!exist) return BadRequest("Department not found");

        if (w.DepartmentId == newDepartmentId) return NoContent();

        w.DepartmentId = newDepartmentId;
        w.UpdateAt = DateTime.UtcNow;
        await _db.SaveChangesAsync(ct);

        return Ok();
    }

}
