using Microsoft.EntityFrameworkCore;
using TrackingServiceCore.Models;
using TrackingServiceCore.RepoInterfaces;
using TrackingServiceInfrastructure.Connection;

namespace TrackingServiceInfrastructure.Repositories;

public class CarrierRepository : BaseRepository<Carrier>, ICarrierRepository
{
    public CarrierRepository(AppDbContext context) : base(context) { }

    public async Task<Carrier?> GetByNameAsync(string name)
    {
        return await _dbSet.FirstOrDefaultAsync(c => c.Name == name);
    }
}