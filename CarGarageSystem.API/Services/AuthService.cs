using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using CarGarageSystem.API.Data;
using CarGarageSystem.API.DTOs;
using CarGarageSystem.API.Models;

namespace CarGarageSystem.API.Services;

public interface IAuthService
{
    Task<AuthResponse> LoginAsync(LoginRequest request);
    Task<AuthResponse> RegisterAsync(RegisterRequest request);
}

public class AuthService : IAuthService
{
    private readonly AppDbContext _context;
    private readonly IConfiguration _config;
    private readonly ILogger<AuthService> _logger;

    public AuthService(AppDbContext context, IConfiguration config, ILogger<AuthService> logger)
    {
        _context = context;
        _config = config;
        _logger = logger;
    }

    public async Task<AuthResponse> LoginAsync(LoginRequest request)
    {
        _logger.LogInformation("Login attempt for user: {Username}", request.Username);

        var user = await _context.Users
            .FirstOrDefaultAsync(u => u.Username == request.Username);

        if (user == null)
        {
            _logger.LogWarning("Login failed - user not found: {Username}", request.Username);
            throw new UnauthorizedAccessException("Invalid username or password.");
        }

        _logger.LogInformation("User found. PasswordHash starts with: {HashPrefix}",
            user.PasswordHash.Length > 7 ? user.PasswordHash[..7] : "TOO_SHORT");

        bool passwordValid;
        try
        {
            passwordValid = BCrypt.Net.BCrypt.Verify(request.Password, user.PasswordHash);
        }
        catch (BCrypt.Net.SaltParseException ex)
        {
            _logger.LogError(ex, "BCrypt SaltParseException for user {Username}. Hash length: {Length}, Hash prefix: {Prefix}",
                user.Username, user.PasswordHash.Length,
                user.PasswordHash.Length > 10 ? user.PasswordHash[..10] : user.PasswordHash);

            // Hash in DB is corrupt or not BCrypt format - rehash if plain-text matches
            if (user.PasswordHash == request.Password)
            {
                _logger.LogWarning("Plain-text password detected for user {Username}. Rehashing.", user.Username);
                user.PasswordHash = BCrypt.Net.BCrypt.HashPassword(request.Password);
                await _context.SaveChangesAsync();
                passwordValid = true;
            }
            else
            {
                throw new UnauthorizedAccessException("Invalid username or password.");
            }
        }

        if (!passwordValid)
        {
            _logger.LogWarning("Login failed - wrong password for user: {Username}", request.Username);
            throw new UnauthorizedAccessException("Invalid username or password.");
        }

        _logger.LogInformation("Login successful for user: {Username}", request.Username);
        return GenerateToken(user);
    }

    public async Task<AuthResponse> RegisterAsync(RegisterRequest request)
    {
        if (await _context.Users.AnyAsync(u => u.Username == request.Username))
            throw new InvalidOperationException("Username is already taken.");

        if (await _context.Users.AnyAsync(u => u.Email == request.Email))
            throw new InvalidOperationException("Email is already registered.");

        var hash = BCrypt.Net.BCrypt.HashPassword(request.Password);
        _logger.LogInformation("Registering user {Username}. Hash starts with: {HashPrefix}",
            request.Username, hash[..7]);

        var user = new User
        {
            Username = request.Username,
            Email = request.Email,
            PasswordHash = hash,
            Role = "User",
            CreatedAt = DateTime.UtcNow
        };

        _context.Users.Add(user);
        await _context.SaveChangesAsync();

        // Verify the hash was saved correctly by re-reading from DB
        var savedUser = await _context.Users.FirstAsync(u => u.Username == request.Username);
        var verifyResult = BCrypt.Net.BCrypt.Verify(request.Password, savedUser.PasswordHash);
        _logger.LogInformation("Post-register verify for {Username}: {Result}. Saved hash starts with: {HashPrefix}",
            request.Username, verifyResult, savedUser.PasswordHash[..7]);

        return GenerateToken(user);
    }

    private AuthResponse GenerateToken(User user)
    {
        var jwtSettings = _config.GetSection("Jwt");
        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtSettings["Key"]!));
        var credentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);
        var expiresAt = DateTime.UtcNow.AddHours(double.Parse(jwtSettings["ExpireHours"] ?? "24"));

        var claims = new[]
        {
            new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
            new Claim(ClaimTypes.Name, user.Username),
            new Claim(ClaimTypes.Email, user.Email),
            new Claim(ClaimTypes.Role, user.Role)
        };

        var token = new JwtSecurityToken(
            issuer: jwtSettings["Issuer"],
            audience: jwtSettings["Audience"],
            claims: claims,
            expires: expiresAt,
            signingCredentials: credentials
        );

        return new AuthResponse
        {
            Token = new JwtSecurityTokenHandler().WriteToken(token),
            Username = user.Username,
            Email = user.Email,
            Role = user.Role,
            ExpiresAt = expiresAt
        };
    }
}
