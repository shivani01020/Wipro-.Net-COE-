namespace EventManagement.Application.Users;

public interface IUserManagementService
{
    Task<List<object>> GetAllUsersAsync();
    Task<bool> UpdateUserRoleAsync(int userId, int roleId);
}