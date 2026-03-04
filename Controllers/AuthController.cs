using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using BCrypt.Net;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using sws.Data;
using sws.Models;
using sws.Dtos;

namespace sws.Controllers;

[Route("api/[controller]")]
[ApiController]
public class AuthController : ControllerBase
{
    private readonly ApplicationDbContext _context;
    private readonly IConfiguration _configuration;

    public AuthController(ApplicationDbContext context, IConfiguration configuration)
    {
        _context = context;
        _configuration = configuration;
    }

    [HttpPost("register")]
    public async Task<IActionResult> Register([FromBody] RegisterDto dto)
    {
        if (await _context.Soldiers.AnyAsync(s => s.ServiceNumber == dto.ServiceNumber || s.Email == dto.Email))
            return BadRequest("Service Number or Email already exists");

        var soldier = new Soldier
        {
            ServiceNumber = dto.ServiceNumber,
            FirstName = dto.FirstName,
            MiddleName = dto.MiddleName,
            LastName = dto.LastName,
            Email = dto.Email,
            PhoneNumber = dto.PhoneNumber,
            Rank = dto.Rank,
            UnitID = dto.UnitID,
            Service = dto.Service,
            Role = dto.Role,
            PasswordHash = BCrypt.Net.BCrypt.HashPassword(dto.Password)
        };

        _context.Soldiers.Add(soldier);
        await _context.SaveChangesAsync();
        return Ok("Registration successful");
    }

    [HttpPost("login")]
    public async Task<IActionResult> Login([FromBody] LoginDto dto)
    {
        var soldier = await _context.Soldiers
            .FirstOrDefaultAsync(s => s.ServiceNumber == dto.ServiceNumber);

        if (soldier == null || !BCrypt.Net.BCrypt.Verify(dto.Password, soldier.PasswordHash))
            return Unauthorized("Invalid credentials");

        var token = GenerateJwtToken(soldier);
        return Ok(new { Token = token });
    }

    [HttpPost("forgot-password")]
    public async Task<IActionResult> ForgotPassword([FromBody] ForgotPasswordDto dto)
    {
        var soldier = await _context.Soldiers.FirstOrDefaultAsync(s => s.Email == dto.Email);
        if (soldier == null) return NotFound("Soldier not found");

        soldier.PasswordHash = BCrypt.Net.BCrypt.HashPassword(dto.NewPassword);
        await _context.SaveChangesAsync();
        return Ok("Password reset successful");
    }

    private string GenerateJwtToken(Soldier soldier)
    {
        var jwtSettings = _configuration.GetSection("Jwt");
        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtSettings["Key"]!));
        var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

        var claims = new[]
        {
            new Claim(ClaimTypes.NameIdentifier, soldier.ServiceNumber),
            new Claim(ClaimTypes.Role, soldier.Role.ToString()),
            new Claim(ClaimTypes.Email, soldier.Email),
            new Claim("UnitID", soldier.UnitID.ToString())
        };

        var token = new JwtSecurityToken(
            issuer: jwtSettings["Issuer"],
            audience: jwtSettings["Audience"],
            claims: claims,
            expires: DateTime.Now.AddMinutes(int.Parse(jwtSettings["ExpiryMinutes"]!)),
            signingCredentials: creds);

        return new JwtSecurityTokenHandler().WriteToken(token);
    }
}