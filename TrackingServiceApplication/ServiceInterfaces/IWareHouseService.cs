using TrackingServiceShared.Dtos.WareHouse;

namespace TrackingServiceApplication.ServiceInterfaces;

public interface IWarehouseService
{
    Task<IEnumerable<WarehouseDto>> GetAllAsync();
    Task<WarehouseDto?> GetByIdAsync(int id);
    Task<WarehouseDto?> GetByCodeAsync(string code);
    Task<WarehouseDto> CreateAsync(CreateWarehouseDto dto);
    Task UpdateAsync(int id, UpdateWarehouseDto dto);
    Task DeleteAsync(int id);
}