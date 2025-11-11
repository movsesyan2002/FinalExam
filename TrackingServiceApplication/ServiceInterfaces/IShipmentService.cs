using TrackingServiceShared.Dtos.Shipment;

namespace TrackingServiceApplication.ServiceInterfaces;

public interface IShipmentService
{
    Task<IEnumerable<ShipmentDto>> GetAllAsync();
    Task<ShipmentDto?> GetByIdAsync(int id);
    Task<ShipmentDto?> GetByTrackingNumberAsync(string trackingNumber);
    Task<ShipmentDto> CreateAsync(CreateShipmentDto dto);
    Task UpdateAsync(int id, UpdateShipmentDto dto);
    Task DeleteAsync(int id);

    Task<IEnumerable<ShipmentDto>> FilterAsync(
        string? status = null,
        string? destinationCountry = null,
        int? carrierId = null,
        int page = 1,
        int pageSize = 20);
    
}