using TrackingServiceCore.Models;
using TrackingServiceShared.Dtos.Role;

namespace TrackingServiceApplication.ServiceInterfaces;

public interface IRoleService
{
    Task<IEnumerable<RoleDto>> GetAllAsync();
    Task<RoleDto?> GetByIdAsync(int id);
    Task<RoleDto?> GetByNameAsync(string name);
    Task<IEnumerable<RoleDto>> GetRolesForUserAsync(int userId);
    Task<RoleDto> CreateAsync(CreateRoleDto dto);
    Task UpdateAsync(int id, UpdateRoleDto dto);
    Task DeleteAsync(int id);
}