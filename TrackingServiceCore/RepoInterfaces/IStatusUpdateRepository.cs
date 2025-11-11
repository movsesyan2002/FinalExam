using TrackingServiceCore.Models;

namespace TrackingServiceCore.RepoInterfaces;

public interface IStatusUpdateRepository : IBaseRepository<StatusUpdate>
{
    Task<IEnumerable<StatusUpdate>> GetByShipmentIdAsync(int shipmentId);
    Task<StatusUpdate?> GetLatestForShipmentAsync(int shipmentId);
}