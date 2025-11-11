using AutoMapper;
using TrackingServiceApplication.ServiceInterfaces;
using TrackingServiceCore.Models;
using TrackingServiceCore.RepoInterfaces;
using TrackingServiceShared.Dtos.Role;

namespace TrackingServiceApplication.Services;

public class RoleService : IRoleService
{
    private readonly IRoleRepository _repo;
    private readonly IMapper _mapper;

    public RoleService(IRoleRepository repo, IMapper mapper)
    {
        _repo = repo;
        _mapper = mapper;
    }

    public async Task<IEnumerable<RoleDto>> GetAllAsync()
    {
        var roles = await _repo.GetAllAsync();
        return _mapper.Map<IEnumerable<RoleDto>>(roles);
    }

    public async Task<RoleDto?> GetByIdAsync(int id)
    {
        var role = await _repo.GetByIdAsync(id);
        return _mapper.Map<RoleDto?>(role);
    }

    public async Task<RoleDto?> GetByNameAsync(string name)
    {
        var role = await _repo.GetByNameAsync(name);
        return _mapper.Map<RoleDto?>(role);
    }

    public async Task<IEnumerable<RoleDto>> GetRolesForUserAsync(int userId)
    {
        var roles = await _repo.GetRolesForUserAsync(userId);
        return _mapper.Map<IEnumerable<RoleDto>>(roles);
    }

    public async Task<RoleDto> CreateAsync(CreateRoleDto dto)
    {
        var entity = _mapper.Map<Role>(dto);
        await _repo.CreateAsync(entity);
        await _repo.SaveChangesAsync();
        return _mapper.Map<RoleDto>(entity);
    }

    public async Task UpdateAsync(int id, UpdateRoleDto dto)
    {
        var entity = await _repo.GetByIdAsync(id)
                     ?? throw new KeyNotFoundException("Role not found");

        _mapper.Map(dto, entity);
        await _repo.UpdateAsync(entity);
        await _repo.SaveChangesAsync();
    }

    public async Task DeleteAsync(int id)
    {
        var entity = await _repo.GetByIdAsync(id)
                     ?? throw new KeyNotFoundException("Role not found");

        await _repo.DeleteAsync(entity);
        await _repo.SaveChangesAsync();
    }
}