using EventManagement.Application.Authentication;
using EventManagement.Domain.Entities;
using EventManagement.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace EventManagement.Infrastructure.Authentication;

public class AuthService : IAuthService
{
    private readonly EventManagementDbContext _context;
    private readonly PasswordService _passwordService;
    private readonly JwtService _jwtService;

    public AuthService(
    EventManagementDbContext context,
    PasswordService passwordService,
    JwtService jwtService)
{
    _context = context;
    _passwordService = passwordService;
    _jwtService = jwtService;
}

    public async Task<AuthResponse> RegisterAsync(RegisterRequest request)
    {
        var existingUser = await _context.Users
            .FirstOrDefaultAsync(u => u.Email == request.Email);

        if (existingUser != null)
        {
            throw new InvalidOperationException("Email already registered.");
        }

        var participantRole = await _context.Roles
            .FirstOrDefaultAsync(r => r.Name == "Participant");

        if (participantRole == null)
        {
            throw new InvalidOperationException("Participant role not found.");
        }

        var user = new User
        {
            FullName = request.FullName,
            Email = request.Email,
            RoleId = participantRole.Id
        };

        user.PasswordHash = _passwordService.HashPassword(user, request.Password);

        _context.Users.Add(user);
        await _context.SaveChangesAsync();

        return new AuthResponse
        {
            UserId = user.Id,
            FullName = user.FullName,
            Email = user.Email,
            Role = participantRole.Name,
            Token = _jwtService.GenerateToken(user)
        };
    }

    public async Task<AuthResponse> LoginAsync(LoginRequest request)
    {
        var user = await _context.Users
            .Include(u => u.Role)
            .FirstOrDefaultAsync(u => u.Email == request.Email);

        if (user == null)
        {
            throw new InvalidOperationException("Invalid email or password.");
        }

        var isPasswordValid = _passwordService.VerifyPassword(
            user,
            user.PasswordHash,
            request.Password);

        if (!isPasswordValid)
        {
            throw new InvalidOperationException("Invalid email or password.");
        }

        return new AuthResponse
        {
            UserId = user.Id,
            FullName = user.FullName,
            Email = user.Email,
            Role = user.Role?.Name ?? string.Empty,
            Token = _jwtService.GenerateToken(user)
        };
    }
    public async Task<AuthResponse> UpdateProfileAsync(
    int userId,
    UpdateProfileRequest request)
{
    var user = await _context.Users
        .Include(u => u.Role)
        .FirstOrDefaultAsync(u => u.Id == userId);

    if (user == null)
        throw new InvalidOperationException("User not found.");

    var emailExists = await _context.Users
        .AnyAsync(u => u.Email == request.Email && u.Id != userId);

    if (emailExists)
        throw new InvalidOperationException("Email is already registered.");

    user.FullName = request.FullName;
    user.Email = request.Email;

    await _context.SaveChangesAsync();

    var token = _jwtService.GenerateToken(user);

    return new AuthResponse
    {
        UserId = user.Id,
        FullName = user.FullName,
        Email = user.Email,
        Role = user.Role!.Name,
        Token = token
    };
}

public async Task<bool> ResetPasswordAsync(ResetPasswordRequest request)
{
    var user = await _context.Users
        .FirstOrDefaultAsync(u => u.Email == request.Email);

    if (user == null)
        return false;

    user.PasswordHash = _passwordService.HashPassword(
        user,
        request.NewPassword);

    await _context.SaveChangesAsync();

    return true;
}
}