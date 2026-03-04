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
//[Authorize]
public class PassController : ControllerBase
{
    private readonly ApplicationDbContext _context;

    public PassController(ApplicationDbContext context) => _context = context;

    [HttpPost("apply")]
    public async Task<IActionResult> ApplyPass([FromBody] ApplyPassDto dto)
    {
        var serviceNumber = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        if (string.IsNullOrEmpty(serviceNumber)) return Unauthorized();

        var pass = new Pass
        {
            Reason = dto.Reason,
            Duration = dto.Duration,
            Destination = dto.Destination,
            ServiceNumber = serviceNumber
        };

        _context.Passes.Add(pass);
        await _context.SaveChangesAsync();
        return Ok("Pass applied successfully");
    }

    [HttpGet("my-passes")]
    public async Task<IActionResult> GetMyPasses()
    {
        var serviceNumber = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        var passes = await _context.Passes.Where(p => p.ServiceNumber == serviceNumber).ToListAsync();
        return Ok(passes);
    }

    [HttpPost("approve-hod/{pid}")]
    [Authorize(Roles = "HOD")]
    public async Task<IActionResult> ApproveHOD(int pid)
    {
        var pass = await _context.Passes.FindAsync(pid);
        if (pass == null) return NotFound();
        pass.HODapproved = true;
        await _context.SaveChangesAsync();
        return Ok("HOD approved");
    }

    [HttpPost("approve-adjutant/{pid}")]
    [Authorize(Roles = "Adjutant")]
    public async Task<IActionResult> ApproveAdjutant(int pid)
    {
        var pass = await _context.Passes.FindAsync(pid);
        if (pass == null) return NotFound();
        pass.Adjutantapproved = true;
        await _context.SaveChangesAsync();
        return Ok("Adjutant approved");
    }

    [HttpPost("approve-co/{pid}")]
    [Authorize(Roles = "CommandingOfficer")]
    public async Task<IActionResult> ApproveCO(int pid)
    {
        var pass = await _context.Passes.FindAsync(pid);
        if (pass == null) return NotFound();
        pass.CommandingOfficerApproved = true;
        await _context.SaveChangesAsync();
        return Ok("Commanding Officer approved");
    }
}