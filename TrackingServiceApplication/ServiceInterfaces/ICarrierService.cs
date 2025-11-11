using TrackingServiceShared.Dtos.Carrier;

namespace TrackingServiceApplication.ServiceInterfaces;

public interface ICarrierService
{
    Task<IEnumerable<CarrierDto>> GetAllAsync();
    Task<CarrierDto?> GetByIdAsync(int id);
    Task<CarrierDto?> GetByNameAsync(string name);
    Task<CarrierDto> CreateAsync(CreateCarrierDto dto);
    Task UpdateAsync(int id, CreateCarrierDto dto);
    Task DeleteAsync(int id);
}