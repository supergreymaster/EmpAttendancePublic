using EmpAttendance.Domain.Entities;
using EmpAttendance.Infrastructure;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using EmpAttendance.Domain.DTO.Position;

[Route("api/[controller]")]
[ApiController]
public class PositionsController : ControllerBase
{
    private readonly AppDbContext _db;
    public PositionsController(AppDbContext db) => _db = db;


    [HttpGet]
    public async Task<ActionResult<IEnumerable<PositionDto>>> GetPositions()
    {
        var positions = await _db.Positions
            .Where(p => p.Deleted == null) // если вы используете soft delete
            .Select(p => new PositionDto
            (
                p.Id,
                p.Title,
                p.RateHour
            ))
            .ToListAsync();

        return Ok(positions);
    }

    /* === 1) Добавить должность === */
    // POST api/positions
    [HttpPost]
    public async Task<ActionResult<int>> Create(PositionCreateDto dto)
    {
        var p = new Position
        {
            Title = dto.Title,
            RateHour = dto.RateHour,
            CreateBy = "API",
            CreateAt = DateTime.Now
        };
        _db.Positions.Add(p);
        await _db.SaveChangesAsync();
        return Ok(p.Id);
    }

    /* === 2) Обновить должность === */
    // PUT api/positions
    [HttpPut]
    public async Task<IActionResult> Update(PositionUpdateDto dto)
    {
        var p = await _db.Positions.FirstOrDefaultAsync(x => x.Id == dto.Id && x.Deleted == null);
        if (p is null) return NotFound();

        p.Title = dto.Title;
        p.RateHour = dto.RateHour;
        p.UpdateAt = DateTime.Now;
        p.UpdateBy = "API";
        await _db.SaveChangesAsync();
        return NoContent();
    }



}
