using AiDocAnalyzer.Api.Data;
using AiDocAnalyzer.Api.Models;
using AiDocAnalyzer.Api.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity;

namespace AiDocAnalyzer.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly AppDbContext _db;
    private readonly JwtTokenService _jwt;
    private readonly PasswordHasher<User> _hasher = new();

    public AuthController(AppDbContext db, JwtTokenService jwt)
    {
        _db = db; _jwt = jwt;
    }

    public record RegisterDto(string UserName, string Email, string Password);
    public record LoginDto(string UserName, string Password);

    [HttpPost("register")]
    public async Task<ActionResult> Register(RegisterDto dto)
    {
        if (await _db.Users.AnyAsync(u => u.UserName == dto.UserName))
            return BadRequest("Username taken");

        var user = new User { UserName = dto.UserName, Email = dto.Email };
        user.PasswordHash = _hasher.HashPassword(user, dto.Password);

        _db.Users.Add(user);
        await _db.SaveChangesAsync();
        return Ok();
    }

    [HttpPost("login")]
    public async Task<ActionResult<string>> Login(LoginDto dto)
    {
        var user = await _db.Users.SingleOrDefaultAsync(u => u.UserName == dto.UserName);
        if (user is null) return Unauthorized();

        var result = _hasher.VerifyHashedPassword(user, user.PasswordHash, dto.Password);
        if (result == PasswordVerificationResult.Failed) return Unauthorized();

        var token = _jwt.CreateToken(user.Id, user.UserName, user.Role);
        return Ok(token);
    }
}
