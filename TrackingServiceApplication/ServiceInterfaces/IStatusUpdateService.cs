using TrackingServiceShared.Dtos.StatusUpdate;

namespace TrackingServiceApplication.ServiceInterfaces;

public interface IStatusUpdateService
{
    Task<IEnumerable<StatusUpdateDto>> GetByShipmentIdAsync(int shipmentId);
    Task<StatusUpdateDto> CreateAsync(CreateStatusUpdateDto dto);
    Task<StatusUpdateDto?> GetLatestForShipmentAsync(int shipmentId);
}