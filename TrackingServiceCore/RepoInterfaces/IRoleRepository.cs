using TrackingServiceCore.Models;

namespace TrackingServiceCore.RepoInterfaces;

public interface IRoleRepository : IBaseRepository<Role>
{
    Task<Role?> GetByNameAsync(string roleName);
    Task<IEnumerable<Role>> GetRolesForUserAsync(int userId);
}