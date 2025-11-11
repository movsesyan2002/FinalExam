using Microsoft.EntityFrameworkCore;
using TrackingServiceCore.Models;
using TrackingServiceCore.RepoInterfaces;
using TrackingServiceInfrastructure.Connection;

namespace TrackingServiceInfrastructure.Repositories;

public class StatusUpdateRepository : BaseRepository<StatusUpdate>, IStatusUpdateRepository
{
    public StatusUpdateRepository(AppDbContext context) : base(context) { }

    public async Task<IEnumerable<StatusUpdate>> GetByShipmentIdAsync(int shipmentId)
    {
        return await _dbSet
            .Where(su => su.ShipmentId == shipmentId)
            .OrderByDescending(su => su.Timestamp)
            .ToListAsync();
    }

    public async Task<StatusUpdate?> GetLatestForShipmentAsync(int shipmentId)
    {
        return await _dbSet
            .Where(su => su.ShipmentId == shipmentId)
            .OrderByDescending(su => su.Timestamp)
            .FirstOrDefaultAsync();
    }
}