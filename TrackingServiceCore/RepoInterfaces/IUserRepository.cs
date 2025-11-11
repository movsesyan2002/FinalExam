using TrackingServiceCore.Models;

namespace TrackingServiceCore.RepoInterfaces;

public interface IUserRepository : IBaseRepository<User>
{
    Task<User?> GetByEmailAsync(string email);
    Task<User?> GetUserWithRolesAsync(int userId);
    Task<bool> EmailExistsAsync(string email);
}