using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Lab10appsempr.Application.Interfaces;
using Lab10appsempr.Domain.Entities;
using Lab10_appsempr.DTO;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;

namespace Lab10_appsempr.Controller;

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly IUserRepository _userRepository;
    private readonly IConfiguration _configuration;

    public AuthController(IUserRepository userRepository, IConfiguration configuration)
    {
        _userRepository = userRepository;
        _configuration  = configuration;
    }

    [HttpPost("login")]
    public async Task<IActionResult> Login([FromBody] LoginRequestDTO request)
    {
        var users = await _userRepository.GetAllAsync();
        var user  = users.FirstOrDefault(u =>
            u.Username == request.Username &&
            u.PasswordHash == request.Password);

        if (user is null)
            return Unauthorized(new { message = "Credenciales inválidas" });

        var token = GenerateToken(user.UserId.ToString(), user.Username);
        return Ok(new { token });
    }

    [HttpPost("register")]
    public async Task<IActionResult> Register([FromBody] RegisterRequestDTO request)
    {
        var existing = await _userRepository.GetAllAsync();
        if (existing.Any(u => u.Username == request.Username))
            return Conflict(new { message = "El username ya está en uso" });

        var user = new User
        {
            UserId       = Guid.NewGuid(),
            Username     = request.Username,
            Email        = request.Email,
            PasswordHash = request.Password,
            CreatedAt    = DateTime.SpecifyKind(DateTime.UtcNow, DateTimeKind.Unspecified)
        };

        await _userRepository.AddAsync(user);

        var token = GenerateToken(user.UserId.ToString(), user.Username);
        return CreatedAtAction(nameof(Login), new { message = "Usuario registrado", token });
    }

    private string GenerateToken(string userId, string username)
    {
        var jwtSection = _configuration.GetSection("Jwt");
        var key        = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtSection["Key"]!));
        var creds      = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);
        var expiry     = DateTime.UtcNow.AddMinutes(double.Parse(jwtSection["DurationInMinutes"]!));

        var claims = new[]
        {
            new Claim(JwtRegisteredClaimNames.Sub,  userId),
            new Claim(JwtRegisteredClaimNames.Name, username),
            new Claim(JwtRegisteredClaimNames.Jti,  Guid.NewGuid().ToString())
        };

        var token = new JwtSecurityToken(
            issuer:             jwtSection["Issuer"],
            audience:           jwtSection["Audience"],
            claims:             claims,
            expires:            expiry,
            signingCredentials: creds
        );

        return new JwtSecurityTokenHandler().WriteToken(token);
    }
}
