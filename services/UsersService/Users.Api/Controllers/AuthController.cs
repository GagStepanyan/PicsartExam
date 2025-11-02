using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using BCrypt.Net;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Users.Application.DTOs;
using Users.Domain.Entities;
using Users.Infrastructure;
using Users.Application.Services;
using Users.Domain.Common;


namespace Users.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly AppUserDbContext _db;
    private readonly IConfiguration _cfg;
    private readonly AuthService _authService;

    public AuthController(AppUserDbContext db, IConfiguration cfg, AuthService authServie)
    {
        _db = db; 
        _cfg = cfg;
        _authService = authServie;
    }

    [HttpPost("register")]
    public async Task<IActionResult> Register([FromBody] RegisterRequest request, CancellationToken cancellationToken)
    {
        var result = await _authService.RegisterAsync(request, cancellationToken);

        if (!result.IsSuccess)
            return BadRequest(new { error = result.ErrorMessage });

        return Ok(result.Value);
    }

    [HttpPost("login")]
    public async Task<IActionResult> Login([FromBody] LoginRequest request, CancellationToken cancellationToken)
    {
        var result = await _authService.LoginAsync(request, cancellationToken);

        if (!result.IsSuccess)
            return Unauthorized(new { error = result.ErrorMessage });

        return Ok(new { token = result.Value });
    }


    [Authorize]
    [HttpGet("me")]
    public async Task<IActionResult> Me(CancellationToken cancellationToken)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

        if (userId is null)
            return Unauthorized();

        var result = await _authService.GetMeAsync(Guid.Parse(userId), cancellationToken);

        if (!result.IsSuccess)
            return BadRequest(new { error = result.ErrorMessage});

        return Ok(result.Value);
    }

    //private string GenerateJwt(User user)
    //{
    //    var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_cfg["Jwt:Key"]!));
    //    var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

    //    var claims = new[]
    //    {
    //        new Claim(JwtRegisteredClaimNames.Sub, user.Email),
    //        new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
    //        new Claim(ClaimTypes.Name, user.Username),
    //        new Claim(ClaimTypes.Role, user.Role)
    //    };

    //    var jwt = new JwtSecurityToken(
    //        issuer: _cfg["Jwt:Issuer"],
    //        audience: _cfg["Jwt:Audience"],
    //        claims: claims,
    //        expires: DateTime.UtcNow.AddHours(6),
    //        signingCredentials: creds);

    //    return new JwtSecurityTokenHandler().WriteToken(jwt);
    //}
}

