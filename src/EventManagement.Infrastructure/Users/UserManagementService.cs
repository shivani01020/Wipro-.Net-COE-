using EventManagement.Application.Users;
using EventManagement.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace EventManagement.Infrastructure.Users;

public class UserManagementService : IUserManagementService
{
    private readonly EventManagementDbContext _context;

    public UserManagementService(EventManagementDbContext context)
    {
        _context = context;
    }

    public async Task<List<object>> GetAllUsersAsync()
    {
        return await _context.Users
            .Include(u => u.Role)
            .OrderBy(u => u.Id)
            .Select(u => new
            {
                u.Id,
                u.FullName,
                u.Email,
                Role = u.Role!.Name,
                u.CreatedAt
            })
            .Cast<object>()
            .ToListAsync();
    }

    public async Task<bool> UpdateUserRoleAsync(int userId, int roleId)
    {
        var user = await _context.Users
            .FirstOrDefaultAsync(u => u.Id == userId);

        var roleExists = await _context.Roles
            .AnyAsync(r => r.Id == roleId);

        if (user == null || !roleExists)
            return false;

        user.RoleId = roleId;

        await _context.SaveChangesAsync();

        return true;
    }
}