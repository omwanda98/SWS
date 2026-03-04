using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using sws.Data;
using sws.Dtos;
using sws.Models;

namespace sws.Controllers;

[Route("api/[controller]")]
[ApiController]
//[Authorize(Roles = nameof(UserRole.CommandingOfficer))]   // or "CommandingOfficer"
public class UnitController : ControllerBase
{
    private readonly ApplicationDbContext _context;

    public UnitController(ApplicationDbContext context)
    {
        _context = context;
    }

    // GET: api/Unit  → list all units (minimal info)
    [HttpGet]
    public async Task<ActionResult<IEnumerable<UnitResponseDto>>> GetUnits()
    {
        var units = await _context.Units
            .Select(u => new UnitResponseDto
            {
                UnitID = u.UnitID,
                UnitName = u.UnitName,
                SoldierCount = u.Soldiers.Count
            })
            .ToListAsync();

        return Ok(units);
    }

    // GET: api/Unit/5
    [HttpGet("{id}")]
    public async Task<ActionResult<UnitResponseDto>> GetUnit(int id)
    {
        var unit = await _context.Units
            .Where(u => u.UnitID == id)
            .Select(u => new UnitResponseDto
            {
                UnitID = u.UnitID,
                UnitName = u.UnitName,
                SoldierCount = u.Soldiers.Count
            })
            .FirstOrDefaultAsync();

        if (unit == null) return NotFound();
        return Ok(unit);
    }

    // POST: api/Unit  → create new unit
    [HttpPost]
    public async Task<ActionResult<UnitResponseDto>> CreateUnit([FromBody] UnitCreateDto dto)
    {
        if (!ModelState.IsValid) return BadRequest(ModelState);

        var unit = new Unit
        {
            UnitName = dto.UnitName.Trim()
        };

        _context.Units.Add(unit);
        await _context.SaveChangesAsync();

        var response = new UnitResponseDto
        {
            UnitID = unit.UnitID,
            UnitName = unit.UnitName,
            SoldierCount = 0
        };

        return CreatedAtAction(nameof(GetUnit), new { id = unit.UnitID }, response);
    }

    //// PUT: api/Unit/5  → update existing unit
    [HttpPut("{id}")]
    public async Task<IActionResult> UpdateUnit(int id, [FromBody] UnitUpdateDto dto)
    {
        if (id != dto.UnitID) return BadRequest("ID mismatch");

        var unit = await _context.Units.FindAsync(id);
        if (unit == null) return NotFound();

        if (!ModelState.IsValid) return BadRequest(ModelState);

        unit.UnitName = dto.UnitName.Trim();

        _context.Entry(unit).State = EntityState.Modified;
        await _context.SaveChangesAsync();

        return NoContent();   // or return Ok(new UnitResponseDto { ... })
    }

    // DELETE: api/Unit/5
    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteUnit(int id)
    {
        var unit = await _context.Units
            .Include(u => u.Soldiers)   // optional: check if has soldiers
            .FirstOrDefaultAsync(u => u.UnitID == id);

        if (unit == null) return NotFound();

        if (unit.Soldiers.Any())
            return BadRequest("Cannot delete unit with assigned soldiers.");

        _context.Units.Remove(unit);
        await _context.SaveChangesAsync();

        return NoContent();
    }
}