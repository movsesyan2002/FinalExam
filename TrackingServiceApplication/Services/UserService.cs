using AutoMapper;
using TrackingServiceApplication.ServiceInterfaces;
using TrackingServiceCore.Models;
using TrackingServiceCore.RepoInterfaces;
using TrackingServiceShared.Dtos.User;

namespace TrackingServiceApplication.Services;

public class UserService : IUserService
{
    private readonly IUserRepository _repo;
    private readonly IMapper _mapper;

    public UserService(IUserRepository repo, IMapper mapper)
    {
        _repo = repo;
        _mapper = mapper;
    }

    public async Task<IEnumerable<UserDto>> GetAllAsync()
    {
        var users = await _repo.GetAllAsync();
        return _mapper.Map<IEnumerable<UserDto>>(users);
    }

    public async Task<UserDto?> GetByIdAsync(int id)
    {
        var user = await _repo.GetUserWithRolesAsync(id);
        return user == null ? null : _mapper.Map<UserDto>(user);
    }

    public async Task<UserDto> CreateAsync(CreateUserDto dto)
    {
        var entity = _mapper.Map<User>(dto);
        await _repo.CreateAsync(entity);
        await _repo.SaveChangesAsync();
        return _mapper.Map<UserDto>(entity);
    }

    public async Task UpdateAsync(int id, UpdateUserDto dto)
    {
        var entity = await _repo.GetByIdAsync(id)
                     ?? throw new KeyNotFoundException("User not found");
        _mapper.Map(dto, entity);
        await _repo.UpdateAsync(entity);
        await _repo.SaveChangesAsync();
    }

    public async Task DeleteAsync(int id)
    {
        var entity = await _repo.GetByIdAsync(id)
                     ?? throw new KeyNotFoundException("User not found");
        await _repo.DeleteAsync(entity);
        await _repo.SaveChangesAsync();
    }
}