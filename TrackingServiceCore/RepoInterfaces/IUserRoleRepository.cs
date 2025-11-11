using TrackingServiceCore.Models;

namespace TrackingServiceCore.RepoInterfaces;

public interface IUserRoleRepository : IBaseRepository<UserRole>
{
    Task<IEnumerable<UserRole>> GetByUserIdAsync(int userId);
    Task<IEnumerable<UserRole>> GetByRoleIdAsync(int roleId);
    Task<UserRole?> GetAsync(int userId, int roleId);
}