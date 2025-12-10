using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using FileBox.Application.DTOs.Requests.Auth;
using FileBox.Application.DTOs.Responses.Auth;
using FileBox.Application.Services.Interfaces;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Microsoft.IdentityModel.Tokens;

namespace FileBox.Application.Services.Implementations;

public class AuthService : IAuthService
{
    private readonly IConfiguration _configuration;
    private readonly ILogger<AuthService> _logger;

    public AuthService(
        IConfiguration configuration,
        ILogger<AuthService> logger)
    {
        _configuration = configuration;
        _logger = logger;
    }
    
    public async Task<LoginResponseDto?> LoginAsync(LoginRequestDto loginDto)
    {
        var adminUsername = _configuration["Admin:Username"];
        var adminPassword = _configuration["Admin:Password"];

        if (loginDto.Username != adminUsername || loginDto.Password != adminPassword)
        {
            _logger.LogWarning($"Failed login attempt for username: {loginDto.Username}");
            return null;
        }

        var token = GenerateJwtToken(loginDto.Username);
        var expiryMinutes = int.Parse(_configuration["Jwt:ExpiryInMinutes"] ?? "60");
        var expiresAt = DateTime.UtcNow.AddMinutes(expiryMinutes);
        
        _logger.LogInformation($"User {loginDto.Username} logged in successfully");

        return await Task.FromResult(new LoginResponseDto
        {
            Token = token,
            ExpiresAt = expiresAt,
            TokenType = "Bearer"
        });
    }

    private string GenerateJwtToken(string username)
    {
        var jwtKey = _configuration["Jwt:Key"] ??
                     throw new InvalidOperationException("JWT Key not configured");
        var jwtIssuer = _configuration["Jwt:Issuer"] ??
                        throw new InvalidOperationException("JWT Issuer not configured");
        var jwtAudience = _configuration["Jwt:Audience"] ??
                          throw new InvalidOperationException("JWT Audience not configured");
        var expiryMinutes = int.Parse(_configuration["Jwt:ExpiryInMinutes"] ?? "60");
        
        var securityKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtKey));
        var credentials = new SigningCredentials(securityKey, SecurityAlgorithms.HmacSha256);

        var claims = new[]
        {
            new Claim(ClaimTypes.Name, username),
            new Claim(ClaimTypes.Role, "Admin"),
            new Claim(
                JwtRegisteredClaimNames.Iat,
                DateTimeOffset.UtcNow.ToUnixTimeSeconds().ToString())
        };

        var token = new JwtSecurityToken(
            issuer: jwtIssuer,
            audience: jwtAudience,
            claims: claims,
            expires: DateTime.UtcNow.AddMinutes(expiryMinutes),
            signingCredentials: credentials);
        
        return new JwtSecurityTokenHandler().WriteToken(token);
    }
}