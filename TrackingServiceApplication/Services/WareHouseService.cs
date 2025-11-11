using AutoMapper;
using TrackingServiceApplication.ServiceInterfaces;
using TrackingServiceCore.Models;
using TrackingServiceCore.RepoInterfaces;
using TrackingServiceShared.Dtos.WareHouse;

namespace TrackingServiceApplication.Services;

public class WarehouseService : IWarehouseService
{
    private readonly IWarehouseRepository _repo;
    private readonly IMapper _mapper;

    public WarehouseService(IWarehouseRepository repo, IMapper mapper)
    {
        _repo = repo;
        _mapper = mapper;
    }

    public async Task<IEnumerable<WarehouseDto>> GetAllAsync()
    {
        var warehouses = await _repo.GetAllAsync();
        return _mapper.Map<IEnumerable<WarehouseDto>>(warehouses);
    }

    public async Task<WarehouseDto?> GetByIdAsync(int id)
    {
        var warehouse = await _repo.GetByIdAsync(id);
        return _mapper.Map<WarehouseDto?>(warehouse);
    }

    public async Task<WarehouseDto?> GetByCodeAsync(string code)
    {
        var warehouse = await _repo.GetByCodeAsync(code);
        return _mapper.Map<WarehouseDto?>(warehouse);
    }

    public async Task<WarehouseDto> CreateAsync(CreateWarehouseDto dto)
    {
        var entity = _mapper.Map<Warehouse>(dto);
        await _repo.CreateAsync(entity);
        await _repo.SaveChangesAsync();
        return _mapper.Map<WarehouseDto>(entity);
    }

    public async Task UpdateAsync(int id, UpdateWarehouseDto dto)
    {
        var entity = await _repo.GetByIdAsync(id)
                     ?? throw new KeyNotFoundException("Warehouse not found");

        _mapper.Map(dto, entity);
        await _repo.UpdateAsync(entity);
        await _repo.SaveChangesAsync();
    }

    public async Task DeleteAsync(int id)
    {
        var entity = await _repo.GetByIdAsync(id)
                     ?? throw new KeyNotFoundException("Warehouse not found");
        await _repo.DeleteAsync(entity);
        await _repo.SaveChangesAsync();
    }
}