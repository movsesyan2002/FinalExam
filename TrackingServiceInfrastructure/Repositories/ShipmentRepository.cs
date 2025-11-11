using Microsoft.EntityFrameworkCore;
using TrackingServiceCore.Enums;
using TrackingServiceCore.Models;
using TrackingServiceCore.RepoInterfaces;
using TrackingServiceInfrastructure.Connection;

namespace TrackingServiceInfrastructure.Repositories;

public class ShipmentRepository : BaseRepository<Shipment>, IShipmentRepository
{
    public ShipmentRepository(AppDbContext context) : base(context) { }

    public async Task<Shipment?> GetByTrackingNumberAsync(string trackingNumber)
    {
        return await _dbSet
            .Include(s => s.Carrier)
            .Include(s => s.Warehouse)
            .Include(s => s.StatusUpdates)
            .FirstOrDefaultAsync(s => s.TrackingNumber == trackingNumber);
    }

    public async Task<IEnumerable<Shipment>> GetByUserIdAsync(int userId)
    {
        return await _dbSet
            .Include(s => s.StatusUpdates)
            .Where(s => s.UserId == userId)
            .ToListAsync();
    }

    public async Task<IEnumerable<Shipment>> FilterAsync(
        string? status = null,
        string? destinationCountry = null,
        int? carrierId = null,
        int page = 1,
        int pageSize = 20)
    {
        var query = _dbSet
            .Include(s => s.Carrier)
            .Include(s => s.Warehouse)
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(status) &&
            Enum.TryParse<ShipmentStatus>(status, true, out var parsed))
            query = query.Where(s => s.CurrentStatus == parsed);

        if (!string.IsNullOrWhiteSpace(destinationCountry))
            query = query.Where(s => s.DestinationCountry == destinationCountry);

        if (carrierId.HasValue)
            query = query.Where(s => s.CarrierId == carrierId.Value);

        return await query
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();
    }
}