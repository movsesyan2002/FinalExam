using Microsoft.EntityFrameworkCore;
using TrackingServiceCore.Models;
using TrackingServiceCore.RepoInterfaces;
using TrackingServiceInfrastructure.Connection;

namespace TrackingServiceInfrastructure.Repositories;

public class WareHouseRepository : BaseRepository<Warehouse>, IWarehouseRepository
{
    public WareHouseRepository(AppDbContext context) : base(context) { }

    public async Task<Warehouse?> GetByCodeAsync(string code)
    {
        return await _dbSet.FirstOrDefaultAsync(w => w.Code == code);
    }
}