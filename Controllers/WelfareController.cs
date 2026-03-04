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
public class WelfareController : ControllerBase
{
    private readonly ApplicationDbContext _context;

    public WelfareController(ApplicationDbContext context) => _context = context;

    [HttpPost("request")]
    public async Task<IActionResult> RequestWelfare([FromBody] WelfareRequestDto dto)
    {
        var serviceNumber = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        if (string.IsNullOrEmpty(serviceNumber)) return Unauthorized();

        var request = new WelfareRequest
        {
            ServiceNumber = serviceNumber,
            UnitID = dto.UnitID,
            Item = dto.Item
        };

        _context.WelfareRequests.Add(request);
        await _context.SaveChangesAsync();
        return Ok("Welfare request submitted");
    }

    [HttpGet("my-requests")]
    public async Task<IActionResult> GetMyRequests()
    {
        var serviceNumber = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        var requests = await _context.WelfareRequests.Where(r => r.ServiceNumber == serviceNumber).ToListAsync();
        return Ok(requests);
    }

    [HttpPost("approve/{id}")]
    [Authorize(Roles = "CommandingOfficer")]
    public async Task<IActionResult> Approve(int id)
    {
        var request = await _context.WelfareRequests.FindAsync(id);
        if (request == null) return NotFound();
        request.Status = "Approved";
        await _context.SaveChangesAsync();
        return Ok("Welfare request Approved");
    }

    [HttpPost("reject/{id}")]
    [Authorize(Roles = "CommandingOfficer")]
    public async Task<IActionResult> Reject(int id)
    {
        var request = await _context.WelfareRequests.FindAsync(id);
        if (request == null) return NotFound();
        request.Status = "Notapproved";
        await _context.SaveChangesAsync();
        return Ok("Welfare request Notapproved");
    }
}