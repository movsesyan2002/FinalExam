using TrackingServiceCore.Models;

namespace TrackingServiceCore.RepoInterfaces;

public interface IShipmentRepository : IBaseRepository<Shipment>
{
    Task<Shipment?> GetByTrackingNumberAsync(string trackingNumber);
    Task<IEnumerable<Shipment>> GetByUserIdAsync(int userId);
    Task<IEnumerable<Shipment>> FilterAsync(
        string? status = null,
        string? destinationCountry = null,
        int? carrierId = null,
        int page = 1,
        int pageSize = 20);
}