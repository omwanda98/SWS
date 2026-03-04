using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using sws.Data;
using sws.Dtos;
using sws.Models;

namespace sws.Controllers;

[Route("api/[controller]")]
[ApiController]
[Authorize]
public class LeaveController : ControllerBase
{
    private readonly ApplicationDbContext _context;

    public LeaveController(ApplicationDbContext context) => _context = context;

    [HttpPost("apply")]
    public async Task<IActionResult> ApplyLeave([FromBody] ApplyLeaveDto dto)
    {
        var serviceNumber = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        if (string.IsNullOrEmpty(serviceNumber)) return Unauthorized();

        var leave = new Leave
        {
            Reason = dto.Reason,
            Duration = dto.Duration,
            Destination = dto.Destination,
            ServiceNumber = serviceNumber
        };

        _context.Leaves.Add(leave);
        await _context.SaveChangesAsync();
        return Ok("Leave applied successfully");
    }

    [HttpGet("my-leaves")]
    public async Task<IActionResult> GetMyLeaves()
    {
        var serviceNumber = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        var leaves = await _context.Leaves.Where(l => l.ServiceNumber == serviceNumber).ToListAsync();
        return Ok(leaves);
    }

    [HttpPost("approve-hod/{lid}")]
    [Authorize(Roles = "HOD")]
    public async Task<IActionResult> ApproveHOD(int lid)
    {
        var leave = await _context.Leaves.FindAsync(lid);
        if (leave == null) return NotFound();
        leave.HODapproved = true;
        await _context.SaveChangesAsync();
        return Ok("HOD approved");
    }

    [HttpPost("approve-adjutant/{lid}")]
    [Authorize(Roles = "Adjutant")]
    public async Task<IActionResult> ApproveAdjutant(int lid)
    {
        var leave = await _context.Leaves.FindAsync(lid);
        if (leave == null) return NotFound();
        leave.Adjutantapproved = true;
        await _context.SaveChangesAsync();
        return Ok("Adjutant approved");
    }

    [HttpPost("approve-co/{lid}")]
    [Authorize(Roles = "CommandingOfficer")]
    public async Task<IActionResult> ApproveCO(int lid)
    {
        var leave = await _context.Leaves.FindAsync(lid);
        if (leave == null) return NotFound();
        leave.CommandingOfficerApproved = true;
        await _context.SaveChangesAsync();
        return Ok("Commanding Officer approved");
    }
}