using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using EmpAttendance.Infrastructure;
using EmpAttendance.Domain.Entities;
using EmpAttendance.Domain.DTO.Attendance;
using System.Linq;
using EmpAttendance.Domain.DTO.TypeAttendance;

[ApiController]
[Route("api/[controller]")]
public class AttendanceController : ControllerBase
{
    private readonly AppDbContext _db;
    public AttendanceController(AppDbContext db) => _db = db;

    /* ===== 1) Табель за месяц по одному сотруднику ===== */
    // GET api/attendance/monthly?year=2025&month=6&workerId=5
    [HttpGet("monthly")]
    public async Task<ActionResult<AttendanceMonthlyRowDto>> GetMonthlyForWorker(
       int year, int month, int workerId)
    {
        var attendances = await _db.Attendances
            .Include(a => a.Worker).ThenInclude(w => w.Position)
            .Include(a => a.TypeAttendance)
            .Where(a => a.DateWork.Year == year
                     && a.DateWork.Month == month
                     && a.Deleted == null
                     && a.WorkerId == workerId)
            // ─────────────  !!! фильтр одинаковых (WorkerId, DateWork)  ─────────────
            .GroupBy(a => new { a.WorkerId, a.DateWork.Date })
            .Select(g => g                       // выбираем «главную» запись группы
                .OrderByDescending(a => a.UpdateAt ?? a.CreateAt) // самая свежая
                .First())
            .ToListAsync();

        // Worker гарантированно есть либо в списке, либо берём отдельно
        var worker = attendances.FirstOrDefault()?.Worker
                  ?? await _db.Workers
                       .Include(w => w.Position)
                       .FirstOrDefaultAsync(w => w.Id == workerId);

        if (worker is null) return NotFound();

        int daysInMonth = DateTime.DaysInMonth(year, month);      // 28..31, а не «30»

        var dayValues = Enumerable.Range(1, daysInMonth)
            .Select(day =>
            {
                var rec = attendances.FirstOrDefault(a => a.DateWork.Day == day);
                if (rec is null)
                    return new AttendanceTableCellDto(day, "", 0, "#FFFFFF", -1);

                bool worked = rec.HourWork > 0;

                return new AttendanceTableCellDto(
                    day,
                    rec.TypeAttendance.Code,
                    worked ? rec.HourWork : 0,
                    worked ? "#FFFFFF" : rec.TypeAttendance.Notes ?? "#FFFFFF",
                    rec.TypeAttendance.Id
                );
            })
            .ToList();

        var rowDto = new AttendanceMonthlyRowDto(
            worker.Id,
            worker.Name,
            worker.Position?.Title ?? "",
            dayValues);

        return Ok(rowDto);
    }

    /* =====  ===== */
    // GET api/by-code
    [HttpGet("by-code")]
    public async Task<ActionResult<int>> GetIdByCode(string code)
    {
        var typeAttendance = await _db.TypeAttendances
            .Where(t => t.Code == code)
            .FirstOrDefaultAsync();

        if (typeAttendance == null)
            return NotFound();

        return Ok(typeAttendance.Id);
    }

    /* =====  Добавить запись ===== */
    // POST api/attendance
    [HttpPost("create")]
    public async Task<IActionResult> Create(AttendanceCreateDto dto)
    {
        var entity = new Attendance
        {
            WorkerId = dto.WorkerId,
            DateWork = dto.DateWork,
            HourWork = dto.HourWork,
            TypeAttendanceId = dto.TypeAttendanceId,
            CreateBy = "API",
            CreateAt = DateTime.Now
        };

        _db.Attendances.Add(entity);
        await _db.SaveChangesAsync();

        //var result = new AttendanceResponseDto(entity.Id, entity.DateWork,
        //    entity.HourWork, entity.TypeAttendance.Code,
        //    entity.Worker?.Name ?? "", entity.Worker?.Position?.Title ?? "");

        return NoContent();
    }

    /* ===== 3) Получить одну запись (служебно) ===== */
    [HttpGet("{id}")]
    public async Task<ActionResult<AttendanceResponseDto>> GetById(int id)
    {
        var a = await _db.Attendances
            .Include(x => x.Worker).ThenInclude(w => w.Position)
            .Include(x => x.TypeAttendance)
            .FirstOrDefaultAsync(x => x.Id == id);

        if (a == null) return NotFound();

        return new AttendanceResponseDto(a.Id, a.DateWork, a.HourWork,
            a.TypeAttendance.Code, a.Worker.Name, a.Worker.Position?.Title ?? "");
    }

    /* ===== 4) Редактировать ===== */
    // PUT api/attendance
    [HttpPut]
    public async Task<IActionResult> Update(AttendanceCreateDto dto)
    {
        var a = await _db.Attendances
            .FirstOrDefaultAsync(x => x.WorkerId == dto.WorkerId && x.DateWork.Date == dto.DateWork.Date && x.Deleted == null);

        if (a == null) return NotFound();

        a.HourWork = dto.HourWork;
        a.TypeAttendanceId = dto.TypeAttendanceId;
        a.UpdateAt = DateTime.Now;
        a.UpdateBy = "API";

        await _db.SaveChangesAsync();
        return NoContent();
    }

    /* ===== 5) Удалить (Soft Delete) ===== */
    // POST api/attendance/delete
    [HttpPost("delete")]
    public async Task<IActionResult> DeleteByWorkerAndDate([FromBody] AttendanceCreateDto dto)
    {
        var a = await _db.Attendances
            .FirstOrDefaultAsync(x => x.WorkerId == dto.WorkerId && x.DateWork.Date == dto.DateWork.Date && x.Deleted == null);

        if (a == null) return NotFound();

        // Soft delete — ставим дату удаления
        a.Deleted = DateTime.Now;
        a.UpdateAt = DateTime.Now;
        a.UpdateBy = "API";

        await _db.SaveChangesAsync();
        return NoContent();
    }

    // GET api/attendance/typeattendance
    [HttpGet("typeattendance")]
    public async Task<ActionResult<IEnumerable<TypeAttendanceDto>>> GetAll(CancellationToken ct)
    {
        var list = await _db.TypeAttendances
            .Where(t => t.Deleted == null)            
            .Select(t => new TypeAttendanceDto(
                t.Id,
                t.Title,
                t.Code,
                t.Notes                                 
            ))
            .ToListAsync(ct);

        return Ok(list);
    }
}
